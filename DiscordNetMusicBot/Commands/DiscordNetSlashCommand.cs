using System.Collections;
using BotInterface.SlashCommands;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;
using MusicBotBase.SlashCommands;

namespace DiscordNetMusicBot.Commands
{
    public class DiscordNetSlashCommand : BotSlashCommand
    {
        protected readonly DiscordSocketClient _client;

        private readonly IEqualityComparer _socketSlashCmdComparer;

        protected IEqualityComparer SocketSlashCmdComparer
        {
            get => _socketSlashCmdComparer;
            init
            {
                if (value == null)
                    _socketSlashCmdComparer = new SocketSlashCommandEqualityComparer();
                else
                    _socketSlashCmdComparer = value;
            }
        }

        protected async override ValueTask<ulong> DeleteGuildCommandAsyncInternal(ulong guildId)
        {
            var guild = _client.GetGuild(guildId) ?? throw new ArgumentException($"Failed to get guild {guildId}");
            var cmdId = GuildIds![guildId];
            var cmd = await guild.GetApplicationCommandAsync(cmdId);
            if (cmd == null)
                throw new InvalidOperationException("Failed to get guild command by id with \"DiscordNet.GetApplicationCommandAsync()\".");
            await cmd.DeleteAsync();
            return cmd.Id;
        }

        protected async override ValueTask<ulong> RegisterGuildCommandAsyncInternal(ulong guildId)
        {
            var guild = _client.GetGuild(guildId);
            if (guild == null)
                throw new ArgumentException($"Failed to get guild with guild id {guildId}");
            // Check stuff in already existed commands:
            _logger.LogInformation($"Trying to found {ToString()} in guild applications command list by equality pattern...");
            foreach (var existedCmd in await guild.GetApplicationCommandsAsync())
            {
                if (SocketSlashCmdComparer.Equals(existedCmd, this))
                {
                    _logger.LogInformation($"{ToString()} found in application guild commands list by equality pattern.");
                    return existedCmd.Id;
                }
            }

            _logger.LogInformation($"Failed to get {ToString()} from already existed guild commands. Trying to register a new one...");

            var appSlashCommands = CommandCreatorHelper.CreateAppCommandProperties(CommandData);
            var cmd = await guild.CreateApplicationCommandAsync(appSlashCommands);
            if (cmd == null)
                return 0;
            return cmd.Id;
        }

        protected async override ValueTask<ulong> DeleteGlobalCommandAsyncInternal()
        {
            var cmd = await _client.GetGlobalApplicationCommandAsync(GlobalId!.Value);
            if (cmd == null)
                throw new InvalidOperationException("Failed to get global command by id with \"DiscordNet.GetGlobalApplicationCommandAsync()\".");
            await cmd.DeleteAsync();
            return cmd.Id;
        }

        protected async override ValueTask<ulong> RegisterGlobalCommandAsyncInternal()
        {
            // Try to find command in global command's list first by equality comparer first:
            _logger.LogInformation($"Trying to found {ToString()} in global applications command list by equality pattern...");
            foreach (var socketCmd in await _client.GetGlobalApplicationCommandsAsync())
            {
                if (SocketSlashCmdComparer.Equals(socketCmd, this))
                {
                    _logger.LogInformation($"Command {ToString()} was already regestered with id {socketCmd.Id}");
                    return socketCmd.Id;
                }
            }

            _logger.LogInformation($"Failed to get {ToString()} command from already existed global commands. Trying to register a new one...");

            var cmdProps = CommandCreatorHelper.CreateAppCommandProperties(CommandData);
            var cmd = await _client.CreateGlobalApplicationCommandAsync(cmdProps);
            if (cmd == null)
                throw new InvalidOperationException("Failed to create global application command.");
            return cmd.Id;
        }

        protected async override ValueTask DeleteCommandFromAllGuildsAsyncInternal()
        {
            foreach (var guild in _client.Guilds)
            {
                if (!GuildIds!.TryGetValue(guild.Id, out var cmdId))
                {
                    _logger.LogError($"Failed to get command \"{ToString()}\" for guild \"{guild.Name}\", id {guild.Id}");
                    continue;
                }
                var cmd = await guild.GetApplicationCommandAsync(cmdId);
                await cmd.DeleteAsync();
                _logger.LogInformation($"Command \"{ToString()}\", id {cmd.Id} was successfully deleted from the guild \"{guild.Name}\", id {guild.Id}.");
            }
        }

        protected async override ValueTask RegisterGuildCommandAsyncInternal()
        {
            bool alreadyRegistered = false;
            foreach (var guild in _client.Guilds)
            {
                if (GuildIds!.TryGetValue(guild.Id, out var _))
                {
                    _logger.LogWarning($"Command \"{ToString()}\" already registered in guild \"{guild.Name}\", id {guild.Id}");
                    continue;
                }

                alreadyRegistered = false;

                // Check if command already exists
                // _logger.LogInformation($"Trying to found {ToString()} in guild applications command list by equality pattern...");
                foreach (var socketCmd in await guild.GetApplicationCommandsAsync())
                {
                    if (SocketSlashCmdComparer.Equals(socketCmd, this))
                    {
                        if (!GuildIds.TryAdd(guild.Id, socketCmd.Id))
                            throw new InvalidOperationException($"Failed to add registered command \"{ToString()}\" to an command dictionary. Guild \"{guild.Name}\", " +
                            $"id {guild.Id}");
                        alreadyRegistered = true;
                        _logger.LogInformation($"{ToString()} already registered on guild \"{guild.Name}\", id: {guild.Id}");
                        break;
                    }
                }

                if (alreadyRegistered)
                    continue;

                var cmdProps = CommandCreatorHelper.CreateAppCommandProperties(CommandData);
                var cmd = await guild.CreateApplicationCommandAsync(cmdProps);
                if (cmd == null)
                    throw new InvalidOperationException($"Failed to create \"{ToString()}\" on guild \"{guild.Name}\", id {guild.Id}");
                if (!GuildIds.TryAdd(guild.Id, cmd.Id))
                    throw new InvalidOperationException($"Failed to add registered command \"{ToString()}\" to an command dictionary. Guild \"{guild.Name}\", " +
                    $"id {guild.Id}");
                _logger.LogInformation($"Command {ToString()}, id {cmd.Id} was successfully registered to a guild \"{guild.Name}\", id {guild.Id}");
            }
        }

        public async override Task<ulong?> GetCommandIdOnGuildAsyncInternal(ulong guildId, IEqualityComparer comparer)
        {
            var guild = _client.GetGuild(guildId);
            if (guild == null)
                throw new ArgumentException($"Failed to get a server with guildId {guildId}.");
            foreach (var cmd in await guild.GetApplicationCommandsAsync())
            {
                if (comparer.Equals(cmd, this))
                    return cmd.Id;
            }
            return null;
        }

        public DiscordNetSlashCommand(DiscordSocketClient client, string commandName, string description, bool nsfw, ILogger logger,
            SlashCommandType commandType = SlashCommandType.Guild, BotSlashCommandOption[]? options = null,
            IEqualityComparer? socketCmdEqualityComparer = null) : base(commandName, description, nsfw, logger, commandType, options)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            SocketSlashCmdComparer = socketCmdEqualityComparer;
        }

        public DiscordNetSlashCommand(DiscordSocketClient client, ILogger logger, BotSlashCommandData data, IEqualityComparer? socketCmdEqualityComparer = null) :
            base(data, logger)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            SocketSlashCmdComparer = socketCmdEqualityComparer;
        }
    }
}
