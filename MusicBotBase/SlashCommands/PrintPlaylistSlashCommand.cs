using System;
using System.Threading.Tasks;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.Users;
using Microsoft.Extensions.Logging;
using MusicBotBase.Utility;

namespace MusicBotBase.SlashCommands
{
	public record PrintPlaylistCommandData : BotSlashCommandData
	{
		public PrintPlaylistCommandData() :
			base(SlashCommandType.Guild, "print-pl", "Print playlist content.", false)
		{ }
	}

	public sealed class PrintPlaylistDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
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
		private readonly ILogger _logger;

		public PrintPlaylistDispatcher(IBotSlashCommand command, ILogger logger) : base(command) =>
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction) => default;

		public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
		{
			if (interaction.GuildId == null)
			{
				await interaction.RespondAsync("This slash interaction should be a guild-only.");
				_logger.LogError($"{ToString()} should be a guild command.");
				return;
			}
			var player = bot.SoundPlayers[interaction.GuildId!.Value];

			if (player.Playlist.Count == 0)
				await interaction.RespondAsync("Playlist is empty.", ephemeral: true);
			else
			{
				var embed = bot.EmbedBuilder.BuildEmbedForPlaylistItems<TEmbedBuilder, TEmbed>(player.Playlist, title: $"Playlist ({player.Playlist.Count} track(s)):");
				await interaction.RespondAsync(embed, ephemeral: true);
			}
		}
	}
}
