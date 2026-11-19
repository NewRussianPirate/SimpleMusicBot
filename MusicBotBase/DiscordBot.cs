using System;
using System.Threading;
using System.Threading.Tasks;
using BotInterface;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using Microsoft.Extensions.Logging;

namespace MusicBotBase
{
	/// <summary>
	/// Base clas for discord bots.
	/// </summary
	public abstract class DiscordBot<TEmbed, TEmbedBuilder> : IBot
		where TEmbedBuilder : IEmbedBuilder<TEmbed>
	{
		protected readonly ILogger _logger;

		protected readonly string _token;

		public abstract IBotSlashCommandHandler CommandHandler { get; }

		public TEmbedBuilder EmbedBuilder { get; init; }

		public bool InitCommandsAfterStart { get; init; }

		protected abstract Task StartAsyncInternal(CancellationToken cancellationToken = default);

		public async Task StartAsync(CancellationToken cancellationToken = default)
		{
			await StartAsyncInternal(cancellationToken);
			if (InitCommandsAfterStart)
			{
				_logger.LogInformation("Trying to register all commands in command handler...");
				await CommandHandler.RegisterAllCommandsAsync();
			}
		}

		public abstract Task StopAsync(CancellationToken cancellationToken = default);

		public DiscordBot(ILogger logger, TEmbedBuilder embedBuilder, string token, bool initCommandsAfterStart = true)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			EmbedBuilder = embedBuilder ?? throw new ArgumentNullException(nameof(embedBuilder));
			_token = string.IsNullOrEmpty(token) ? throw new ArgumentNullException(nameof(token)) : token;
			InitCommandsAfterStart = initCommandsAfterStart;
		}
	}
}
