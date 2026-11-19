#if DISCORD_NET_LIB

using BotInterface.SlashCommands;
using DiscordNetMusicBot;
using DiscordNetMusicBot.Channels;
using DiscordNetMusicBot.Guilds;
using DiscordNetMusicBot.Interactions;
using DiscordNetMusicBot.Users;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MusicBotApplicationBuilder;
using MusicBotApplicationBuilder.Settings;
using MusicBotBase.SlashCommands;
using MusicBotBase.SoundPlayer;

namespace MusicBotApp.DiscordNet
{
	public class DiscordNetHostedBot : HostedMusicBot<DiscordNetMusicBot.MusicBot>
	{
		public DiscordNetHostedBot(IOptions<BotSettings> botSettings,
			Discord.WebSocket.DiscordSocketClient client,
			ILogger logger,
			DiscordNetEmbedBuilder embedBuilder,
			IAsyncSoundPlayerBuilder spBuilder,
			ISlashCommandDispatcherHandler<DiscordNetMusicBot.MusicBot, DiscordNetEmbedBuilder, DiscordNetSlashCommandInteraction, DiscordNetAutocompleteInteraction,
			DiscordNetSlashCmdInteractionOption, DiscordNetAutocompleteOption, Discord.Embed, Action<Discord.MessageProperties>, DiscordNetSlashCommandInteractionData,
			DiscordNetAutocompleteInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser, DiscordNetGuildUser, DiscordNetVoiceChannel> dispatchersHandler,
			IBotSlashCommandHandler? cmdHandler = null)
		{
			var botCfg = botSettings.Value;
			MusicBot = new(client,
			logger,
			embedBuilder,
			botCfg.Token,
			spBuilder,
			dispatchersHandler,
			botCfg.ProvideExternalLibLogging ? logger : null,
			cmdHandler,
			botCfg.EnableLibDaveLogging
			);
		}
	}
}

#endif
