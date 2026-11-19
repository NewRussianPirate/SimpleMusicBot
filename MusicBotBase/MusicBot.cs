using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using BotInterface;
using BotInterface.Interactions;
using BotInterface.SoundPlayer;
using Microsoft.Extensions.Logging;
using MusicBotBase.SoundPlayer;

namespace MusicBotBase
{
	/// <summary>
	/// Base class for all music bot implementations.
	/// </summary>
	public abstract class MusicBot<TMessageDeferProps, TEmbed, TEmbedBuilder> :
		DiscordBot<TEmbed, TEmbedBuilder>,
		IMusicBot
		where TEmbedBuilder : IEmbedBuilder<TEmbed>
	{
		protected readonly IAsyncSoundPlayerBuilder _soundPlayerBuilder;

		protected readonly ConcurrentDictionary<ulong, IAsyncSoundPlayer> _players = new();

		/// <summary>
		/// Create new <see cref="IAsyncSoundPlayer"/> for the joined guild.
		/// </summary>
		protected void UpdateSoundPlayersOnGuildJoin(ulong guildId) => _players.TryAdd(guildId, _soundPlayerBuilder.BuildSoundPlayer());

		/// <summary>
		/// Remove <see cref="IAsyncSoundPlayer"/> from left guild, stop playing and clear the playlist.
		/// </summary>
		protected async Task UpdateSoundPlayersOnGuildLeftAsync(ulong guildId)
		{
			_players.TryRemove(guildId, out var player);
			if (player.Playing)
				await player.StopAsync();
			player.Playlist.Clear();
			_logger.LogInformation($"Sound player was removed for guild {guildId}.");
		}

		public IReadOnlyDictionary<ulong, IAsyncSoundPlayer> SoundPlayers => _players;

		public abstract ValueTask<ulong?> GetVoiceChannelIdAsync(ulong guildId);

		protected MusicBot(ILogger logger, TEmbedBuilder embedBuilder, string token, IAsyncSoundPlayerBuilder spBuilder, bool initCommandsAfterStart = true)
			: base(logger, embedBuilder, token, initCommandsAfterStart) =>
			_soundPlayerBuilder = spBuilder ?? throw new ArgumentNullException(nameof(spBuilder));
	}
}
