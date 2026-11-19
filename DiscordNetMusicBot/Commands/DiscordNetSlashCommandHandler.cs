using BotInterface.SlashCommands;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;

namespace DiscordNetMusicBot.Commands
{
	public class DiscordNetSlashCommandHandler : IBotSlashCommandHandler
	{
		protected readonly HashSet<IBotSlashCommand> _commands;

		protected readonly DiscordSocketClient _client;

		protected readonly ILogger _logger;

		public IEnumerable<IBotSlashCommand> Commands => _commands;

		public void AddCommand(IBotSlashCommand cmd)
		{
			if (!_commands.Add(cmd))
				throw new ArgumentException("This command is already present.");
		}

		public async Task DeleteAllClientCommandsAsync()
		{
			// Delete all global commands:
			_logger.LogWarning($"Deleting all global commands via {nameof(DiscordNetSlashCommandHandler)}.{nameof(DeleteAllClientCommandsAsync)}...");
			foreach (var cmd in await _client.GetGlobalApplicationCommandsAsync())
			{
				await cmd.DeleteAsync();
				_logger.LogWarning($"Global command \"{cmd.Name}\", id {cmd.Id} deleted.");
			}
			_logger.LogWarning("All global client's commands deleted.");

			// Delete all guild commands:
			_logger.LogWarning($"Deleting all guild commands via {nameof(DiscordNetSlashCommandHandler)}.{nameof(DeleteAllClientCommandsAsync)}...");
			foreach (var guild in _client.Guilds)
			{
				foreach (var cmd in await guild.GetApplicationCommandsAsync())
				{
					await cmd.DeleteAsync();
					_logger.LogWarning($"Guild command \"{cmd.Name}\", id {cmd.Id} deleted from the guild \"{guild.Name}\", id {guild.Id}.");
				}
			}
			_logger.LogWarning("All guild client's commands deleted.");
		}

		public DiscordNetSlashCommandHandler(DiscordSocketClient client, ILogger logger)
		{
			_client = client ?? throw new ArgumentNullException(nameof(client));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_commands = new();
		}

		public DiscordNetSlashCommandHandler(DiscordSocketClient client, ILogger logger, IEnumerable<IBotSlashCommand> commands)
		{
			_client = client ?? throw new ArgumentNullException(nameof(client));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_commands = new(commands);
		}
	}
}
