using System;
using System.Threading.Tasks;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.Users;

namespace MusicBotBase.SlashCommands
{
	public abstract class SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :

		IEquatable<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>>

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
		public IBotSlashCommand SlashCommand { get; init; }

		public abstract ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction);

		public abstract ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction);

		public override bool Equals(object? obj)
		{
			// Comapare stuff by slash command itself:
			if (obj == null || obj is not SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> dispatcher)
				return false;
			return SlashCommand.Equals(dispatcher.SlashCommand);
		}

		public bool Equals(SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed,
		TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>? other)
		{
			if (other == null)
				return false;
			return other.SlashCommand == SlashCommand;
		}

		protected SlashCommandDispatcher(IBotSlashCommand command) => SlashCommand = command ?? throw new ArgumentNullException(nameof(command));
	}
}
