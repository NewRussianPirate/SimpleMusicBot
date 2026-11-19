using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BotInterface;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.SoundPlayer;
using BotInterface.Users;
using Microsoft.Extensions.Logging;

namespace MusicBotBase.SlashCommands
{
	public record SkipSlashCommandData : BotSlashCommandData
	{
		public SkipSlashCommandData() :
			base(SlashCommandType.Guild, "skip", "Skip specified amount of tracks", false, new BotSlashCommandOption[1]
			{ new("number", "Set amount of tracks to skip.", ApplicationCommandOptionType.Integer, false, true) })
		{ }
	}

	public class SkipCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
		TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :

		SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
		TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>

		where TEmbedBuilder : IEmbedBuilder<TEmbed>
		where TMusicBot : MusicBot<TMsgProperties, TEmbed, TEmbedBuilder>
		where TSlashInteractionOption : ISlashCommandAppInteractionOption<TSlashInteractionOption>
		where TAutocompOption : IAutocompleteOption
		where TInteractionData : IDiscordAppInteractionData<TSlashInteractionOption>
		where TAutocompInteractionData : IDiscordAppInteractionData<TAutocompOption>
		where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
		where TGuild : IGuild<TEmbed, TMsgProperties, TChannel, TUser>
		where TUser : IUser
		where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser>
		where TGuildUser : IGuildUser<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser>
		where TSlashInteraction : IDiscordSlashCommandInteraction<TSlashInteractionOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>
		where TAutocompleteInteraction : IDiscordAutocompleteInteraction<TAutocompOption, TEmbed, TMsgProperties, TAutocompInteractionData, TChannel,
			TGuild, TUser, TGuildUser, TVoiceChannel>
	{
		protected readonly ILogger _logger;

		protected const int MAX_DESC_LENGTH = 4096;

		public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction)
			=> default;

		/// <summary>
		/// Try append <see cref="ITrack"/>.ToString() to string builder. End of string builder will be removed if sb length more than
		/// discord maximum respond length.
		/// </summary>
		/// <returns>Returns true if success, false if sb length is more than discord maximum respond length.</returns>
		protected bool AppendTrackInfoToOutput(StringBuilder sb, ITrack track)
		{
			sb.AppendLine(track.ToString());
			if (sb.Length > MAX_DESC_LENGTH)
			{
				sb.Remove(MAX_DESC_LENGTH, sb.Length - MAX_DESC_LENGTH);
				return false;
			}
			return true;
		}

		public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
		{
			if (!interaction.GuildId.HasValue)
			{
				await interaction.RespondAsync("This command supported only guilds.", ephemeral: true);
				_logger.LogWarning("SkipTrackInteraction was tried to call on non-guild channel.");
				return;
			}

			int skipCount = 1;
			try
			{
				skipCount = Convert.ToInt32((long)interaction.Data.Options!.First().Value);
			}
			catch (Exception e)
			{
				await interaction.RespondAsync("Failed to parse command argument :()", ephemeral: true);
				_logger.LogError("Failed to get skip count option for the " +
				$"\"{nameof(SkipCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
				TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>)}\" " +
				$"skip slash cmd dispatcher. Exception: {e}");
				return;
			}

			if (skipCount < 1)
			{
				await interaction.RespondAsync("Skip count should be >= 1.", ephemeral: true);
				return;
			}

			if (!bot.SoundPlayers.TryGetValue(interaction.GuildId!.Value, out var player))
			{
				await interaction.RespondAsync("Failed to get sound player related to this server :()", ephemeral: true);
				_logger.LogCritical($"Sound player for the server id \"{interaction.GuildId}\" doesn't exists.");
			}

			if (player.Playlist.Count == 0)
			{
				await interaction.RespondAsync("There is nothing to skip.", ephemeral: true);
				return;
			}

			await interaction.DeferAsync(ephemeral: true);

			TEmbed embed;

			if (skipCount == 1)
			{
				if (!player.Playlist.Peek(out var track) && player.Playing)
					track = player.CurrentTrack!;
				embed = bot.EmbedBuilder.BuildEmbed("Skipped 1 track:", track!.ToString(), Color.Orange, true);
			}
			else if (skipCount >= player.Playlist.Count)
			{
				embed = bot.EmbedBuilder.BuildEmbedForPlaylistItems<TEmbedBuilder, TEmbed>(player.Playlist, Color.Orange.Value,
					$"Skipped {player.Playlist.Count} tracks", true);
				player.Playlist.Clear();
			}
			else
			{
				StringBuilder sb = new(skipCount * 16);
				int actualSkipped = 0;
				bool stopAppend = false;
				for (; actualSkipped < skipCount - 1; actualSkipped++)
				{
					if (!player.Playlist.Dequeue(out var track))
						break;
					if (!stopAppend)
						stopAppend = !AppendTrackInfoToOutput(sb, track!);
				}
				if (!stopAppend)
				{
					if (player.Playlist.Peek(out var track))
					{
						AppendTrackInfoToOutput(sb, track!);
						actualSkipped++;
					}
				}
				embed = bot.EmbedBuilder.BuildEmbed($"Skipped {actualSkipped} tracks:", sb.ToString(), Color.Orange, true);
			}
			if (player.Playing)
				await player.SkipAsync();

			await interaction.ModifyRespondAsync(embed);
		}


		public SkipCommandDispatcher(IBotSlashCommand cmd, ILogger logger) : base(cmd)
			=> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}
}
