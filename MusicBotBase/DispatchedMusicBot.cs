using System;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.Users;
using Microsoft.Extensions.Logging;
using MusicBotBase.SlashCommands;
using MusicBotBase.SoundPlayer;

namespace MusicBotBase
{
	public abstract class DispatchedMusicBot<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :
		MusicBot<TMsgProperties, TEmbed, TEmbedBuilder>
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
		protected readonly SlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
			TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> _cmdDispatcher;

		protected DispatchedMusicBot(ILogger logger, TEmbedBuilder embedBuilder, string token, IAsyncSoundPlayerBuilder spBuilder,
			SlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
			TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> dispatcherHandler,
			bool initCommandsAfterStart = true) :
			base(logger, embedBuilder, token, spBuilder, initCommandsAfterStart) =>
				_cmdDispatcher = dispatcherHandler ?? throw new ArgumentNullException(nameof(dispatcherHandler));
	}
}
