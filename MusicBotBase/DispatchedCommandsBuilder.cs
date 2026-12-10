using System;
using System.Collections.Generic;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.Users;
using Microsoft.Extensions.Logging;
using MusicBotBase.SlashCommands;
using MusicBotBase.Track;

namespace MusicBotBase
{
	/// <summary>
	/// A builder for default <see cref="SlashCommandDispatcher{TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
	/// TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel}"/> command dispatchers.
	/// </summary>
	public class DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>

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
		protected ILogger? _logger;

		protected HashSet<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
			TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>> _cmdDispatchers = new();

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithLogger(ILogger logger)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithHelpCommand(IBotSlashCommand helpSlashCmd, string? helpStr = null)
		{
			if (!_cmdDispatchers.Add(new HelpCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(helpSlashCmd, helpStr)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithHelpCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder, string? helpStr = null)
		{
			if (!_cmdDispatchers.Add(new HelpCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new HelpSlashCommandData()), helpStr)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithStopCommand(IBotSlashCommand stopSlashCmd, ILogger logger)
		{
			if (!_cmdDispatchers.Add(new StopCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(stopSlashCmd, logger ?? throw new ArgumentNullException(nameof(logger)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithStopCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder, ILogger logger)
		{
			if (!_cmdDispatchers.Add(new StopCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new StopSlashCommandData()), logger ?? throw new ArgumentNullException(nameof(logger)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithStopCommand(IBotSlashCommand stopSlashCmd)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new StopCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(stopSlashCmd, _logger)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithStopCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new StopCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new StopSlashCommandData()), _logger)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithSkipCommand(IBotSlashCommand skipSlashCmd)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new SkipCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(skipSlashCmd, _logger)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithSkipCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new SkipCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new SkipSlashCommandData()), _logger)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithSkipCommand(IBotSlashCommand skipSlashCmd, ILogger logger)
		{
			if (!_cmdDispatchers.Add(new SkipCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(skipSlashCmd, logger ?? throw new ArgumentNullException(nameof(logger)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithSkipCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder, ILogger logger)
		{
			if (!_cmdDispatchers.Add(new SkipCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new SkipSlashCommandData()), logger ?? throw new ArgumentNullException(nameof(logger)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintDirectoriesCommand(IBotSlashCommand printDirsCmd,
			ILocalAudioFilesHandler trackHandler)
		{
			if (trackHandler == null)
				throw new ArgumentNullException(nameof(trackHandler));
			if (!_cmdDispatchers.Add(new PrintDirectoriesCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(printDirsCmd, trackHandler)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintDirectoriesCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder, ILocalAudioFilesHandler trackHandler)
		{
			if (!_cmdDispatchers.Add(new PrintDirectoriesCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PrintDirectoriesSlashCommandData()), trackHandler)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintPlaylistCommand(IBotSlashCommand printPlaylistCmd)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new PrintPlaylistDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(printPlaylistCmd, _logger)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintPlaylistCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new PrintPlaylistDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PrintPlaylistCommandData()), _logger)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
		TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintPlaylistCommand(IBotSlashCommand printPlaylistCmd, ILogger logger)
		{
			if (!_cmdDispatchers.Add(new PrintPlaylistDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(printPlaylistCmd, logger ?? throw new ArgumentNullException(nameof(logger)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintPlaylistCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder, ILogger logger)
		{
			if (!_cmdDispatchers.Add(new PrintPlaylistDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PrintPlaylistCommandData()), logger ?? throw new ArgumentNullException(nameof(logger)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayLocalCommand(IBotSlashCommand playLocalCmd,
			ILocalTrackCreator trackCreator,
			ILocalAudioFilesHandler trackHandler,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				playLocalCmd,
				_logger,
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				trackHandler ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayLocalCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder,
			ILocalTrackCreator trackCreator,
			ILocalAudioFilesHandler trackHandler,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				cmdBuilder(new PlayLocalCommandData()),
				_logger,
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				trackHandler ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayLocalCommand(IBotSlashCommand playLocalCmd,
			ILogger logger,
			ILocalTrackCreator trackCreator,
			ILocalAudioFilesHandler trackHandler,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (!_cmdDispatchers.Add(new PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				playLocalCmd,
				logger ?? throw new ArgumentNullException(nameof(logger)),
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				trackHandler ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayLocalCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder,
			ILogger logger,
			ILocalTrackCreator trackCreator,
			ILocalAudioFilesHandler trackHandler,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (!_cmdDispatchers.Add(new PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				cmdBuilder(new PlayLocalCommandData()),
				logger ?? throw new ArgumentNullException(nameof(logger)),
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				trackHandler ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithResumeCommand(IBotSlashCommand resumeCmd,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new ResumeCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(resumeCmd, _logger, msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithResumeCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new ResumeCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new ResumeSlashCommandData()), _logger, msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithResumeCommand(IBotSlashCommand resumeCmd,
			ILogger logger,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (!_cmdDispatchers.Add(new ResumeCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(resumeCmd, logger ?? throw new ArgumentNullException(nameof(logger)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithResumeCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder,
			ILogger logger,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (!_cmdDispatchers.Add(new ResumeCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new ResumeSlashCommandData()), logger ?? throw new ArgumentNullException(nameof(logger)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayRemoteCommand(IBotSlashCommand playRemoteCmd,
			IRemoteTrackCreator trackCreator,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new PlayRemoteDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				playRemoteCmd,
				_logger,
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayRemoteCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder,
			IRemoteTrackCreator trackCreator,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set first.");
			if (!_cmdDispatchers.Add(new PlayRemoteDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				cmdBuilder(new PlayRemoteCommandData()),
				_logger,
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayRemoteCommand(IBotSlashCommand playRemoteCmd,
			ILogger logger,
			IRemoteTrackCreator trackCreator,
			ILocalAudioFilesHandler trackHandler,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (!_cmdDispatchers.Add(new PlayRemoteDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				playRemoteCmd,
				logger ?? throw new ArgumentNullException(nameof(logger)),
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPlayRemoteCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder,
			ILogger logger,
			IRemoteTrackCreator trackCreator,
			ILocalAudioFilesHandler trackHandler,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController)
		{
			if (!_cmdDispatchers.Add(new PlayRemoteDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(
				cmdBuilder(new PlayRemoteCommandData()),
				logger ?? throw new ArgumentNullException(nameof(logger)),
				trackCreator ?? throw new ArgumentNullException(nameof(trackCreator)),
				msgController ?? throw new ArgumentNullException(nameof(msgController)))))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintAlbumsCommand(IBotSlashCommand printAlbumsCmd,
			ILocalAudioFilesHandler trackHandler)
		{
			if (trackHandler == null)
				throw new ArgumentNullException(nameof(trackHandler));
			if (!_cmdDispatchers.Add(new PrintAlbumsCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(printAlbumsCmd, trackHandler)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithPrintAlbumsCommand(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder, ILocalAudioFilesHandler trackHandler)
		{
			if (!_cmdDispatchers.Add(new PrintAlbumsCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PrintAlbumsCommandData()), trackHandler)))
				throw new InvalidOperationException("This command was added already.");
			return this;
		}

		//----------------------------------------------------------------------------------------------------------------------------------------------//

		/// <summary>
		/// Add all commands of <see cref="MusicBotBase.SlashCommands"/> exept help command.
		/// </summary>
		public DispatchedCommandsBuilder<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> WithDefaultCommands(
			Func<BotSlashCommandData, IBotSlashCommand> cmdBuilder,
			ILocalTrackCreator localTrackCreator,
			ILocalAudioFilesHandler trackHandler,
			IRemoteTrackCreator remoteTrackCreator,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> msgController
			)
		{
			if (_logger == null)
				throw new InvalidOperationException("Logger must be set firts.");
			if (localTrackCreator == null)
				throw new ArgumentNullException(nameof(localTrackCreator));
			if (trackHandler == null)
				throw new ArgumentNullException(nameof(trackHandler));
			if (remoteTrackCreator == null)
				throw new ArgumentNullException(nameof(remoteTrackCreator));
			if (msgController == null)
				throw new ArgumentNullException(nameof(msgController));

			_cmdDispatchers.Add(new StopCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new StopSlashCommandData()), _logger));

			_cmdDispatchers.Add(new SkipCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new SkipSlashCommandData()), _logger));

			_cmdDispatchers.Add(new PrintDirectoriesCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PrintDirectoriesSlashCommandData()), trackHandler));

			_cmdDispatchers.Add(new PrintAlbumsCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PrintAlbumsCommandData()), trackHandler));

			_cmdDispatchers.Add(new PrintPlaylistDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PrintPlaylistCommandData()), _logger));

			_cmdDispatchers.Add(new PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PlayLocalCommandData()), _logger, localTrackCreator, trackHandler, msgController));

			_cmdDispatchers.Add(new ResumeCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new ResumeSlashCommandData()), _logger, msgController));

			_cmdDispatchers.Add(new PlayRemoteDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
				TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser,
				TGuildUser, TVoiceChannel>(cmdBuilder(new PlayRemoteCommandData()), _logger, remoteTrackCreator, msgController));

			return this;
		}

		public virtual IReadOnlyCollection<SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption,
			TAutocompOption, TEmbed, TMsgProperties,
			TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>> Build() => _cmdDispatchers;
	}
}
