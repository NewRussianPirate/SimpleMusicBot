using BotInterface.SlashCommands;
using Discord;
using Discord.WebSocket;
using DiscordNetMusicBot.Commands;
using Microsoft.Extensions.Logging;
using MusicBotBase.SoundPlayer;
using MusicBotBase.SlashCommands;
using DiscordNetMusicBot.Interactions;
using DiscordNetMusicBot.Channels;
using DiscordNetMusicBot.Guilds;
using DiscordNetMusicBot.Users;

namespace DiscordNetMusicBot
{
	public class MusicBot : MusicBotBase.MusicBot<Action<MessageProperties>, Embed, DiscordNetEmbedBuilder>
	{
		private bool _started = false;

		protected readonly ILogger? _discordNetLogEventLogger;

		protected readonly DiscordSocketClient _client;

		protected readonly bool _useDefaultThreadPoolForDiscordNetGateawayHandlers;

		protected readonly IBotSlashCommandHandler _cmdHandler;

		protected readonly ISlashCommandDispatcherHandler<MusicBot, DiscordNetEmbedBuilder, DiscordNetSlashCommandInteraction, DiscordNetAutocompleteInteraction,
			DiscordNetSlashCmdInteractionOption, DiscordNetAutocompleteOption, Discord.Embed, Action<Discord.MessageProperties>, DiscordNetSlashCommandInteractionData,
			DiscordNetAutocompleteInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser, DiscordNetGuildUser, DiscordNetVoiceChannel> _dispatchersHandler;

		private ManualResetEventSlim _onReadyReset = new();

		public override IBotSlashCommandHandler CommandHandler => _cmdHandler;

		public override ValueTask<ulong?> GetVoiceChannelIdAsync(ulong guildId)
		{
			var guild = _client.GetGuild(guildId);
			if (guild == null)
				return ValueTask.FromResult<ulong?>(null);
			return new ValueTask<ulong?>(guild.CurrentUser.VoiceChannel == null ? null : guild.CurrentUser.VoiceChannel!.Id);
		}

		protected async override Task StartAsyncInternal(CancellationToken cancellationToken = default)
		{
			if (_started)
				throw new InvalidOperationException($"{nameof(StartAsyncInternal)} was already called.");
			_logger.LogInformation("Starting DiscordNet client...");
			await _client.LoginAsync(TokenType.Bot, _token);
			await _client.StartAsync();
			_onReadyReset.Wait();
			_onReadyReset.Reset();
			_logger.LogInformation("Client started.");
		}

		public async override Task StopAsync(CancellationToken cancellationToken = default)
		{
			_logger.LogInformation("Stopping client...");
			await _client.StopAsync();
			_logger.LogInformation("Client stopped.");
		}

		protected virtual Task OnClientReadyAsyncInternal()
		{
			foreach (var guild in _client.Guilds)
				UpdateSoundPlayersOnGuildJoin(guild.Id);
			return Task.CompletedTask;
		}

		protected async Task OnClientReadyAsync()
		{
			if (_useDefaultThreadPoolForDiscordNetGateawayHandlers)
			{
				var _ = Task.Run(async () =>
				{
					await OnClientReadyAsyncInternal();
					_onReadyReset.Set();
					_logger.LogInformation($"{nameof(OnClientReadyAsync)} completed.");
				});
			}
			else
			{
				await OnClientReadyAsyncInternal();
				_onReadyReset.Set();
			}
		}

		protected virtual Task OnGuildJoinedAsyncInternal(SocketGuild guild)
		{
			UpdateSoundPlayersOnGuildJoin(guild.Id);
			return Task.CompletedTask;
		}

		protected Task OnGuildJoiedAsync(SocketGuild guild)
		{
			if (_useDefaultThreadPoolForDiscordNetGateawayHandlers)
			{
				var _ = Task.Run(async () => await OnGuildJoinedAsyncInternal(guild));
				return Task.CompletedTask;
			}
			return OnGuildJoinedAsyncInternal(guild);
		}

		protected virtual async Task OnGuildLeftAsyncInternal(SocketGuild guild)
		{
			await UpdateSoundPlayersOnGuildLeftAsync(guild.Id);
		}

		protected Task OnGuildLeftAsync(SocketGuild guild)
		{
			if (_useDefaultThreadPoolForDiscordNetGateawayHandlers)
			{
				var _ = Task.Run(async () => await OnGuildJoinedAsyncInternal(guild));
				return Task.CompletedTask;
			}
			return OnGuildJoinedAsyncInternal(guild);
		}

		protected virtual ValueTask OnSlashCommandExecutedAsyncInternal(SocketSlashCommand cmd)
		{
			DiscordNetSlashCommandInteraction interaction = new(_client, cmd);
			return _dispatchersHandler.DispatchSlashCommandAsync(this, interaction);
		}

		protected virtual async Task OnUserVoiceStateUpdatedAsyncInternal(SocketUser user, SocketVoiceState oldState, SocketVoiceState newState)
		{
			// If voice state was updated not because of bot - do nothing
			if (user.Id != _client.CurrentUser.Id)
				return;
			if (newState.VoiceChannel != null)
			{
				// if bot was moved to another VC
				if (oldState.VoiceChannel != null && !object.ReferenceEquals(newState.VoiceChannel, oldState.VoiceChannel))
				{
					var sp = SoundPlayers[newState.VoiceChannel.Guild.Id];
					await sp.StopAsync();
					// using (var audioClient = await newState.VoiceChannel.ConnectAsync(selfDeaf: true))
					// using (var discordAudioStream = audioClient.CreatePCMStream(Discord.Audio.AudioApplication.Music))
					// {
					// 	await sp.PlayAsync(discordAudioStream);
					// 	await discordAudioStream.FlushAsync();
					// }
				}
			}
			else
				await SoundPlayers[oldState.VoiceChannel.Guild.Id].StopAsync();
		}

		protected async Task OnUserVoiceStateUpdatedAsync(SocketUser user, SocketVoiceState oldState, SocketVoiceState newState)
		{
			if (_useDefaultThreadPoolForDiscordNetGateawayHandlers)
			{
				var _ = Task.Run(async () => await OnUserVoiceStateUpdatedAsyncInternal(user, oldState, newState));
			}
			else
				await OnUserVoiceStateUpdatedAsyncInternal(user, oldState, newState);
		}

		protected Task OnSlashCommandExecutedAsync(SocketSlashCommand cmd)
		{
			try
			{
				if (_useDefaultThreadPoolForDiscordNetGateawayHandlers)
				{
					var _ = Task.Run(async () =>
					{
#if RELEASE
						try
						{
							await OnSlashCommandExecutedAsyncInternal(cmd);
						}
						catch (Exception e)
						{
							_logger.LogError($"Failed to dispatch slash interaction. Exception: {e}");
						}
#else
						await OnSlashCommandExecutedAsyncInternal(cmd);
#endif
					});
					return Task.CompletedTask;
				}
				return OnSlashCommandExecutedAsyncInternal(cmd).AsTask();
			}
			catch (Exception e)
			{
				_logger.LogError($"Failed to dispatch slash interaction. Exception: {e}");
				return Task.CompletedTask;
			}
		}

		protected virtual ValueTask OnAutocompleteInteractionExecutedAsyncInternal(SocketAutocompleteInteraction interaction)
		{
			DiscordNetAutocompleteInteraction autocompleteInteraction = new(interaction, _client);
			return _dispatchersHandler.DispatchAutocompleteInteractionAsync(this, autocompleteInteraction);
		}

		protected Task OnAutocompleteInteractionExecutedAsync(SocketAutocompleteInteraction interaction)
		{
			if (_useDefaultThreadPoolForDiscordNetGateawayHandlers)
			{
				var _ = Task.Run(async () => await OnAutocompleteInteractionExecutedAsyncInternal(interaction));
				return Task.CompletedTask;
			}
			return OnAutocompleteInteractionExecutedAsync(interaction);
		}

		private static void Log(ILogger logger, LogMessage arg)
		{
			switch (arg.Severity)
			{
				case LogSeverity.Critical:
					logger.LogCritical(arg.Message);
					break;
				case LogSeverity.Error:
					logger.LogError(arg.Message);
					if (arg.Exception != null)
						logger.LogError("Exception message: {0}", arg.Exception.Message);
					break;
				case LogSeverity.Warning:
					logger.LogWarning(arg.Message);
					break;
				case LogSeverity.Info:
					logger.LogInformation(arg.Message);
					break;
				case LogSeverity.Verbose:
					logger.LogTrace(arg.Message);
					break;
				case LogSeverity.Debug:
					logger.LogDebug(arg.Message);
					break;
				default:
					break;
			}
		}

		private Task OnLogAsync(LogMessage arg)
		{
			if (_discordNetLogEventLogger == null)
				return Task.CompletedTask;
			if (_useDefaultThreadPoolForDiscordNetGateawayHandlers)
			{
				var _ = Task.Run(() => Log(_discordNetLogEventLogger, arg));
			}
			else
				Log(_discordNetLogEventLogger, arg);
			return Task.CompletedTask;
		}

		// An empty dave logger
		private static void LibDaveEmptyLogSink(Discord.LibDave.Binding.LoggingSeverity severity,
			string filePath, int lineNumber, string message)
		{ }

		public MusicBot(DiscordSocketClient client, ILogger logger, DiscordNetEmbedBuilder embedBuilder, string token, IAsyncSoundPlayerBuilder spBuilder,
			ISlashCommandDispatcherHandler<MusicBot, DiscordNetEmbedBuilder, DiscordNetSlashCommandInteraction, DiscordNetAutocompleteInteraction,
			DiscordNetSlashCmdInteractionOption, DiscordNetAutocompleteOption, Discord.Embed, Action<Discord.MessageProperties>, DiscordNetSlashCommandInteractionData,
			DiscordNetAutocompleteInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser, DiscordNetGuildUser, DiscordNetVoiceChannel> dispatchersHandler,
			ILogger? discordNetEventLogger, IBotSlashCommandHandler? cmdHandler = null, bool enableLibdaveLogSink = false, bool initCommandsAfterStart = true,
			bool useDefaultThreadPoolForDiscordNetGateawayHandlers = true) :
				base(logger, embedBuilder, token, spBuilder, initCommandsAfterStart)
		{
			_client = client ?? throw new ArgumentNullException(nameof(client));
			_discordNetLogEventLogger = discordNetEventLogger;
			_dispatchersHandler = dispatchersHandler ?? throw new ArgumentNullException(nameof(dispatchersHandler));
			_useDefaultThreadPoolForDiscordNetGateawayHandlers = useDefaultThreadPoolForDiscordNetGateawayHandlers;
			if (cmdHandler == null)
				_cmdHandler = new DiscordNetSlashCommandHandler(client, logger);
			else
				_cmdHandler = cmdHandler!;

			_client.JoinedGuild += OnGuildJoiedAsync;
			_client.Ready += OnClientReadyAsync;
			_client.SlashCommandExecuted += OnSlashCommandExecutedAsync;
			_client.AutocompleteExecuted += OnAutocompleteInteractionExecutedAsync;
			_client.Log += OnLogAsync;
			_client.UserVoiceStateUpdated += OnUserVoiceStateUpdatedAsync;

			if (!enableLibdaveLogSink)
				Discord.LibDave.Dave.SetLogSink(LibDaveEmptyLogSink);
		}
	}
}
