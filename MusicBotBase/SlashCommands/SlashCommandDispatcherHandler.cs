using System;
using System.Collections.Generic;
using BotInterface.SlashCommands;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.Users;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Collections;

namespace MusicBotBase.SlashCommands
{
	public sealed class SlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :

		ISlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>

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
		private ILogger _logger;

		private HashSet<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>> _dispatchers;

		public SlashCommandDispatcherHandler(ILogger logger, IEnumerable<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction,
			TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties, TInteractionData,
			TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>> dispatchers)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_dispatchers = new(dispatchers);
		}

		public SlashCommandDispatcherHandler(ILogger logger)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_dispatchers = new();
		}

		public SlashCommandDispatcherHandler(ILogger logger, int capacity)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_dispatchers = new(capacity);
		}

		public SlashCommandDispatcherHandler(HashSet<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
			TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>> dispatchers,
			ILogger logger)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_dispatchers = dispatchers ?? throw new ArgumentNullException(nameof(dispatchers));
		}

		public void AddDispatcher(SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
		TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> dispatcher)
		{
			if (!_dispatchers.Add(dispatcher))
				throw new ArgumentException("The same command dispatcher already exists.");
		}

		public ValueTask DispatchSlashCommandAsync(TMusicBot bot, TSlashInteraction interaction)
		{
			foreach (var dispatcher in _dispatchers)
			{
				var cmd = dispatcher.SlashCommand!;

				if (cmd.CommandData.CommandType == SlashCommandType.Global)
				{
					if (cmd.GlobalId == interaction.Data.CommandId)
						return dispatcher.DispatchSlashCommandInteractionAsync(bot, interaction);
				}
				else
				{
					if (interaction.GuildId != null && cmd.GetCommandIdOnGuild(interaction.GuildId!.Value) == interaction.Data.CommandId)
						return dispatcher.DispatchSlashCommandInteractionAsync(bot, interaction);
				}
			}

			_logger.LogError($"Failed to dispatch interaction \"{interaction.Data.Name}\", id {interaction.Data.CommandId}");
			return default;
		}

		public ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction)
		{
			foreach (var dispatcher in _dispatchers)
			{
				var cmd = dispatcher.SlashCommand!;

				if (cmd.CommandData.CommandType == SlashCommandType.Global)
				{
					if (cmd.GlobalId == interaction.Data.CommandId)
						return dispatcher.DispatchAutocompleteInteractionAsync(bot, interaction);
				}
				else
				{
					if (interaction.GuildId != null && cmd.GetCommandIdOnGuild(interaction.GuildId!.Value) == interaction.Data.CommandId)
						return dispatcher.DispatchAutocompleteInteractionAsync(bot, interaction);
				}
			}
			_logger.LogError($"Failed to dispatch autocomplete interaction \"{interaction.Data.Name}\", id {interaction.Data.CommandId}");
			return default;
		}

		public IEnumerator<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
			TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>> GetEnumerator() =>
			_dispatchers.GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator() => _dispatchers.GetEnumerator();
	}
}
