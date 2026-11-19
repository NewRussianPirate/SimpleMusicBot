using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BotInterface.SlashCommands;
using Microsoft.Extensions.Logging;

namespace MusicBotBase.SlashCommands
{
    /// <summary>
    /// Base class for application slash commands.
    /// </summary>
    public abstract class BotSlashCommand : IBotSlashCommand
    {
        /// <summary>
        /// Ids of command for every server where it was registered. Null if command type isn't "guild". Key is guild id, value is command id.
        /// </summary>
        private readonly ConcurrentDictionary<ulong, ulong>? _guildIds;

        protected readonly ILogger _logger;

        /// <summary>
        /// Ids of command for every server where it was registered. Null if command type isn't "guild". Key is guild id, value is command id.
        /// </summary>
        protected ConcurrentDictionary<ulong, ulong>? GuildIds => _guildIds;

        public ulong? GlobalId { get; private set; }

        public BotSlashCommandData CommandData { get; init; }

        /// <summary>
        /// Delete guild command on specified server. Check for the slash command type was already done.
        /// </summary>
        /// <param name="guildId"></param>
        /// <returns>Id of deleted command.</returns>
        protected abstract ValueTask<ulong> DeleteGuildCommandAsyncInternal(ulong guildId);

        protected abstract ValueTask<ulong> DeleteGlobalCommandAsyncInternal();

        protected abstract ValueTask<ulong> RegisterGlobalCommandAsyncInternal();

        /// <summary>
        /// Register guild command for all available servers. Method must add registered command to <see cref="GuildIds"/>.
        /// </summary>
        protected abstract ValueTask RegisterGuildCommandAsyncInternal();

        protected abstract ValueTask DeleteCommandFromAllGuildsAsyncInternal();

        /// <summary>
        /// Register guild command and return id of registered command on specified server.
        /// </summary>
        /// <param name="guildId"> Server's ID.</param>
        protected abstract ValueTask<ulong> RegisterGuildCommandAsyncInternal(ulong guildId);

        /// <summary>
        /// Enumerate all guilds where command was registered as <see cref="KeyValuePair{TKey, TValue}"/> where key is guild, value is command id.
        /// </summary>
        public IEnumerable<KeyValuePair<ulong, ulong>> EnumerateGuilds() => _guildIds.AsEnumerable();

        public async Task DeleteCommandAsync()
        {
            _logger.LogWarning($"Trying to delete {ToString()}...");

            if (CommandData.CommandType == SlashCommandType.Global)
            {
                if (GlobalId == null)
                {
                    _logger.LogError($"Failed to delete {ToString()}: command was not registered.");
                    return;
                }
                try
                {
                    var cmdId = await DeleteGlobalCommandAsyncInternal();
                    _logger.LogWarning($"{ToString()}, id {cmdId} was successfully deleted.");
                    GlobalId = null;
                }
                catch (Exception e)
                {
                    _logger.LogError($"Failed to delete global command {ToString()}. Exception: {e}");
                    return;
                }
            }
            else
            {
                try
                {
                    await DeleteCommandFromAllGuildsAsyncInternal();
                    _guildIds!.Clear();
                    _logger.LogInformation($"Guild command {ToString()}, was successfully deleted from all servers.");
                }
                catch (Exception e)
                {
                    _logger.LogError($"Failed to delete a {ToString()}. Exception: {e}");
                    return;
                }
            }
        }

        public async Task DeleteGuildCommandAsync(ulong guildId)
        {
            if (CommandData.CommandType != SlashCommandType.Guild)
                throw new InvalidOperationException("This is global command.");
            if (!_guildIds!.TryGetValue(guildId, out var _))
                throw new InvalidOperationException("Command wasn't registered.");

            _logger.LogWarning($"Trying to delete {ToString()}...");

            try
            {
                await DeleteGuildCommandAsyncInternal(guildId);
                if (!_guildIds.TryRemove(guildId, out var cmdId))
                    _logger.LogError($"Failed to remove {ToString()}, id {cmdId} from guild dictionary.");
                _logger.LogWarning($"{ToString()}, id \"{cmdId}\" deleted from the guild {guildId}.");
            }
            catch (Exception e)
            {
                _logger.LogError($"Failed to delete {ToString()} from guild {guildId}. Exception: {e}");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsGuildCommandExists(ulong guildId)
        {
            if (CommandData.CommandType == SlashCommandType.Global)
                throw new InvalidOperationException("This is global command.");
            return _guildIds!.TryGetValue(guildId, out var _);
        }

        public async Task RegisterCommandAsync()
        {
            _logger.LogInformation($"Trying to register {ToString()}...");
            if (CommandData.CommandType == SlashCommandType.Global)
            {
                if (GlobalId != null && GlobalId.Value != 0)
                {
                    _logger.LogWarning($"{ToString()} was already registered.");
                    return;
                }
                try
                {
                    var id = await RegisterGlobalCommandAsyncInternal();
                    if (id == 0)
                    {
                        _logger.LogCritical($"Failed to register global command {ToString()}.");
                        return;
                    }
                    GlobalId = id;
                    _logger.LogInformation($"{ToString()}, id {id} was successfully registered.");
                }
                catch (Exception e)
                {
                    _logger.LogCritical($"Failed to register {ToString()}. Exception: {e}");
                    return;
                }
            }
            else
            {
                try
                {
                    await RegisterGuildCommandAsyncInternal();
                    _logger.LogInformation($"{ToString()} was successfully registered.");
                }
                catch (Exception e)
                {
                    _logger.LogCritical($"Failed to register \"{ToString()}\". Exception: {e}");
                    return;
                }
            }
        }

        public async Task RegisterGuildCommandAsync(ulong guildId)
        {
            if (CommandData.CommandType != SlashCommandType.Guild)
                throw new InvalidOperationException("This is global command.");

            if (_guildIds!.TryGetValue(guildId, out var _))
            {
                _logger.LogWarning($"{ToString()} already initialized.");
                return;
            }

            _logger.LogInformation($"Trying to register {ToString()} to guild {guildId}...");

            try
            {
                var id = await RegisterGuildCommandAsyncInternal(guildId);
                if (id == 0)
                {
                    _logger.LogCritical($"Failed to register {ToString()}.");
                    return;
                }

                if (!_guildIds.TryAdd(guildId, id))
                    // This shouldn't happened obviously
                    _logger.LogError("Same guild id key already exists.");
                _logger.LogInformation($"{ToString()} successfully registered.");
            }
            catch (Exception e)
            {
                _logger.LogError($"Failed to register {ToString()}. Exception: {e}");
                return;
            }
        }

        public override string ToString() => (CommandData.CommandType == SlashCommandType.Global ? "Global "
         : "Guild ") + $"slash command \"{CommandData.CommandName}\"";

        public ulong? GetCommandIdOnGuild(ulong guildId)
        {
            if (CommandData.CommandType != SlashCommandType.Guild)
                throw new InvalidOperationException("This isn't guild command.");
            if (_guildIds!.TryGetValue(guildId, out var cmdId))
                return cmdId;
            return null;
        }

        public Task<ulong?> GetCommandIdOnGuildAsync(ulong guildId, IEqualityComparer comparer)
        {
            if (CommandData.CommandType != SlashCommandType.Guild)
                throw new InvalidOperationException("This isn't guild command.");
            return GetCommandIdOnGuildAsyncInternal(guildId, comparer);
        }

        public abstract Task<ulong?> GetCommandIdOnGuildAsyncInternal(ulong guildId, IEqualityComparer comparer);

        public bool Equals(IBotSlashCommand? other)
        {
            if (other == null)
                return false;
            if (GlobalId.HasValue && other.GlobalId.HasValue)
                return GlobalId.Value == other.GlobalId.Value;
            return other.CommandData == CommandData;
        }

        protected BotSlashCommand(ILogger logger) => _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        protected BotSlashCommand(string commandName, string description, bool nsfw, ILogger logger,
            SlashCommandType commandType = SlashCommandType.Guild, BotSlashCommandOption[]? options = null) : this(logger)
        {
            if (string.IsNullOrEmpty(commandName))
                throw new ArgumentNullException(nameof(commandName));
            if (string.IsNullOrEmpty(description))
                throw new ArgumentNullException(nameof(description));

            CommandData = new(commandType, commandName, description, nsfw, options);

            if (commandType == SlashCommandType.Guild)
                _guildIds = new();
        }

        protected BotSlashCommand(BotSlashCommandData data, ILogger logger) : this(logger)
        {
            CommandData = data ?? throw new ArgumentNullException(nameof(logger));
            if (data.CommandType == SlashCommandType.Guild)
                _guildIds = new();
        }
    }
}
