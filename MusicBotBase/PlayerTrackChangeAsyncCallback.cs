using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BotInterface;
using BotInterface.Channels;
using BotInterface.Interactions;
using BotInterface.SoundPlayer;
using BotInterface.Users;
using Microsoft.Extensions.Logging;
using MusicBotBase.Utility;

namespace MusicBotBase
{
	/// <summary>
	/// An async callback that used in play and resume commands for <see cref="IAsyncSoundPlayer.PlayAsync(System.IO.Stream?, Func{ITrack, ValueTask}?)"/>
	/// next track callback.
	/// </summary>
	internal sealed class PlayerTrackChangeAsyncCallback<TEmbed, TEmbedBuilder, TMsgProperties, TChannel, TUser>
	where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
	where TUser : IUser
	where TEmbedBuilder : IEmbedBuilder<TEmbed>
	{
		private readonly ILogger _logger;

		private readonly TEmbedBuilder _emBuilder;

		private readonly TChannel _ch;

		private readonly IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> _playerStatusMsgs;

		private readonly ulong _guildId;

		private readonly uint _nextTracksCountInStatusMsg;

		private readonly IReadOnlyCollection<ITrack> _playlist;

		public PlayerTrackChangeAsyncCallback(ulong guildId, IReadOnlyCollection<ITrack> playlist, ILogger logger, TEmbedBuilder emBuilder, TChannel ch,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> playerStatusMsgs, uint nextTracksCountInStatusMsg = 10)
		{
			_logger = logger;
			_emBuilder = emBuilder;
			_ch = ch;
			_playerStatusMsgs = playerStatusMsgs;
			_guildId = guildId;
			_playlist = playlist ?? throw new ArgumentNullException(nameof(playlist));
			_nextTracksCountInStatusMsg = nextTracksCountInStatusMsg > 10 ?
				throw new ArgumentOutOfRangeException($"{nameof(nextTracksCountInStatusMsg)} must be less or equals 10.") : nextTracksCountInStatusMsg;
		}

		private string CreateTrackListStr(IReadOnlyCollection<ITrack> playlist, ITrack currentTrack)
		{
			// if (playlist.Count == 0)
			// 	return string.Empty;
			// if (playlist.Count == 1)
			// 	return currentTrack.ToString();
			if (playlist.Count <= 1)
				return string.Empty;
			else
			{
				var trackEnumerable = playlist.Take((int)_nextTracksCountInStatusMsg);
				var tookCount = trackEnumerable.Count();
				var trackIter = trackEnumerable.GetEnumerator();
				StringBuilder sb = new(tookCount * 20);
				sb.AppendLine
				(tookCount - 1 == 1 ? "------ *Next track in the playlist:* ------\n" : $"------ *Next {tookCount - 1} tracks in the playlist:* ------\n");
				trackIter.MoveNext();
				bool shouldAppend = true;
				int i = 1;
				while (trackIter.MoveNext() && shouldAppend)
				{
					shouldAppend = sb.AppendDMLine(trackIter.Current.ToString() + $" ({i++})");
					shouldAppend = sb.AppendDMLine("-----------------------------");
				}
				return sb.ToString();
			}
		}

		public async ValueTask InvokeAsync(ITrack track)
		{
			var embedContent = CreateTrackListStr(_playlist, track);
			var embed = _emBuilder.BuildEmbed($"Now playing ({_playlist.Count} in playlist):\n{track.ToString()}", embedContent, Color.Green, true);
			if (!_playerStatusMsgs.TryGetMessage(_guildId, out var msg))
			{
				try
				{
					msg = await _ch!.SendMsgAsync(embed);
					if (!_playerStatusMsgs.TryAddMessage(_guildId, msg))
						_logger.LogError("Failed to add player status message to the messages controller.");
				}
				catch (Exception e)
				{
					_logger.LogError($"Failed to send player status message, exception: {e}");
					return;
				}
			}
			else
			{
				try
				{
					await msg.ModifyMsgAsync(embed);
				}
				catch
				{
					_logger.LogError("Failed to modify player status message. Trying from msg container and creating a new one...");
					try
					{
						var newMsg = await _ch.SendMsgAsync(embed);
						_playerStatusMsgs[_guildId] = newMsg;
					}
					catch
					{
						_logger.LogError($"Failed to send a new status message to a channel \"{_ch.ChannelName}\", channel id: {_ch.Id}, guild id: {_guildId}.");
						if (!_playerStatusMsgs.TryRemoveMessage(_guildId, out var _))
							_logger.LogError("Failed to remove old status message from player message controller.");
					}
				}
			}
		}
	}
}
