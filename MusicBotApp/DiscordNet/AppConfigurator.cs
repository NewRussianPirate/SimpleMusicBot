#if DISCORD_NET_LIB
using Discord.WebSocket;
using DiscordNetMusicBot;
using DiscordNetMusicBot.Channels;
using DiscordNetMusicBot.Commands;
using DiscordNetMusicBot.Guilds;
using DiscordNetMusicBot.Interactions;
using DiscordNetMusicBot.Users;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MusicBotBase;
using MusicBotBase.Models.YtDlp;
using MusicBotBase.SlashCommands;
using MusicBotBase.Track;
using MusicBotBase.Utility;
using MusicBotApplicationBuilder;
using BotInterface.SlashCommands;

namespace MusicBotApp.DiscordNet.AppConfigurator
{
	internal static class BotConfigurator
	{
		internal static void ConfigureBotServices(IHostApplicationBuilder builder)
		{
			// Add DiscordSocketClient:
			builder.Services.AddSingleton<DiscordSocketClient>(new DiscordSocketClient(new DiscordSocketConfig { EnableVoiceDaveEncryption = true }));

			// Register enumerable of command dispatchers:
			builder.Services.AddSingleton<IEnumerable<SlashCommandDispatcher<MusicBot, DiscordNetEmbedBuilder, DiscordNetSlashCommandInteraction,
			DiscordNetAutocompleteInteraction, DiscordNetSlashCmdInteractionOption, DiscordNetAutocompleteOption, Discord.Embed, Action<Discord.MessageProperties>,
			DiscordNetSlashCommandInteractionData, DiscordNetAutocompleteInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser,
			DiscordNetGuildUser, DiscordNetVoiceChannel>>>(n =>
			{
				var msgCtrl = n.GetRequiredService<IGuildUniqueMessagesController<Discord.Embed, Action<Discord.MessageProperties>, DiscordNetChannel, DiscordNetUser>>();
				var mediaInfoExtractor = n.GetRequiredService<IAsyncRemoteMediaInfoExtractor<MediaInfoJson, PlaylistItemInfoJson>>();
				var localTrackCreator = n.GetRequiredService<ILocalTrackCreator>();
				var localTrackHandler = n.GetRequiredService<ILocalAudioFilesHandler>();
				var remoteTrackCreator = n.GetRequiredService<IRemoteTrackCreator>();
				var discordClient = n.GetRequiredService<DiscordSocketClient>();
				var logger = n.GetRequiredService<ILogger>();

				var cmds = new DispatchedCommandsBuilder<MusicBot, DiscordNetEmbedBuilder, DiscordNetSlashCommandInteraction, DiscordNetAutocompleteInteraction,
					DiscordNetSlashCmdInteractionOption, DiscordNetAutocompleteOption, Discord.Embed, Action<Discord.MessageProperties>, DiscordNetSlashCommandInteractionData,
					DiscordNetAutocompleteInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser, DiscordNetGuildUser, DiscordNetVoiceChannel>()
				.WithLogger(logger)
				.WithDefaultCommands((cmdData) => new DiscordNetSlashCommand(discordClient, logger, cmdData),
				localTrackCreator,
				localTrackHandler,
				remoteTrackCreator,
				msgCtrl
				);
				return cmds.Build();
			})
			.RegisterBaseBotServices<MusicBot, DiscordNetEmbedBuilder, DiscordNetSlashCommandInteraction,
			DiscordNetAutocompleteInteraction, DiscordNetSlashCmdInteractionOption, DiscordNetAutocompleteOption, Discord.Embed, Action<Discord.MessageProperties>,
			DiscordNetSlashCommandInteractionData, DiscordNetAutocompleteInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser,
			DiscordNetGuildUser, DiscordNetVoiceChannel>(new DiscordNetEmbedBuilder())
			// Register command handler. Get commands enumerable from dispatcher handler:

			.AddSingleton<IBotSlashCommandHandler>(
				n => new DiscordNetSlashCommandHandler(n.GetRequiredService<DiscordSocketClient>(),
				n.GetRequiredService<ILogger>(),
				n.GetRequiredService<ISlashCommandDispatcherHandler<MusicBot, DiscordNetEmbedBuilder, DiscordNetSlashCommandInteraction,
				DiscordNetAutocompleteInteraction, DiscordNetSlashCmdInteractionOption, DiscordNetAutocompleteOption, Discord.Embed, Action<Discord.MessageProperties>,
				DiscordNetSlashCommandInteractionData, DiscordNetAutocompleteInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser,
				DiscordNetGuildUser, DiscordNetVoiceChannel>>().Select(n => n.SlashCommand)))

			// Add hosted service wrapper for music bot:
			.AddSingleton<IHostedMusicBot, DiscordNetHostedBot>()
			.AddHostedService(n => n.GetRequiredService<IHostedMusicBot>());
		}
	}
}
#endif
