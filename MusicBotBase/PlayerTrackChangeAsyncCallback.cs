using System;
using System.Threading.Tasks;
using BotInterface;
using BotInterface.Channels;
using BotInterface.Interactions;
using BotInterface.SoundPlayer;
using BotInterface.Users;
using Microsoft.Extensions.Logging;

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

		public PlayerTrackChangeAsyncCallback(ulong guildId, ILogger logger, TEmbedBuilder emBuilder, TChannel ch,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> playerStatusMsgs)
		{
			_logger = logger;
			_emBuilder = emBuilder;
			_ch = ch;
			_playerStatusMsgs = playerStatusMsgs;
			_guildId = guildId;
		}

		public async ValueTask InvokeAsync(ITrack track)
		{
			var embed = _emBuilder.BuildEmbedForTrack<TEmbedBuilder, TEmbed>(track, Color.Green, "Now playing:");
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
