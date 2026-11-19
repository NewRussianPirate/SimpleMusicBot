using System.Collections.Generic;
using System.Threading.Tasks;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.Users;

namespace MusicBotBase.SlashCommands
{
	public interface ISlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :

		IEnumerable<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,

		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>>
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
		void AddDispatcher(SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> dispatcher);

		ValueTask DispatchSlashCommandAsync(TMusicBot bot, TSlashInteraction interaction);

		ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction);
	}
}
