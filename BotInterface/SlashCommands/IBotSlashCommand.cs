using System.Collections;

namespace BotInterface.SlashCommands
{
    /// <summary>
    /// Represents a discord slash command.
    /// </summary>
    public interface IBotSlashCommand : IEquatable<IBotSlashCommand>
    {
        /// <summary>
        /// Get <see cref="BotSlashCommandData"/> of the current slash command.
        /// </summary>
        BotSlashCommandData CommandData { get; }

        /// <summary>
        /// Get global ID of the command. <see cref="CommandData"/> should be <see cref="SlashCommandType.Global"/>.
        /// </summary>
        /// <returns>Global ID of the global command or null if command wasn't initialized or it's not global.</returns>
        // /// <exception cref="InvalidOperationException">Throws if the command isn't global or wasn't initialized.</exception>
        ulong? GlobalId { get; }

        /// <summary>
        /// Register command for all available guilds if it's guild command or register as global command if it's global.
        /// </summary>
        Task RegisterCommandAsync();

        /// <summary>
        /// Register guild command to specified server.
        /// </summary>
        /// <param name="guildId">Server id where command should be registered.</param>
        Task RegisterGuildCommandAsync(ulong guildId);

        /// <summary>
        /// Delete command from all guild if it's a guild command or delete global command.
        /// </summary>
        Task DeleteCommandAsync();

        /// <summary>
        /// Delete guild command from specified guild.
        /// </summary>
        /// <param name="guildId">Guild from command should be deleted.</param>
        /// <exception cref="InvalidOperationException">Command isn't guild.</exception>
        Task DeleteGuildCommandAsync(ulong guildId);

        /// <summary>
        /// Get id of the command on specified guild. Returns null if command wasn't registered on specified guild.
        /// </summary>
        /// <exception cref="InvalidOperationException">Command isn't guild.</exception>
        ulong? GetCommandIdOnGuild(ulong guildId);

        /// <summary>
        /// Try to get id of the command on specified guild with a REST request to discord API. Returns null if command wasn't registered on specified guild.
        /// </summary>
        /// <exception cref="InvalidOperationException">Command isn't guild.</exception>
        Task<ulong?> GetCommandIdOnGuildAsync(ulong guildId, IEqualityComparer comparer);

        // /// <summary>
        // /// Enumerate all guilds where command was registered.
        // /// </summary>
        // IEnumerable<ulong> EnumerateGuilds();
    }

    /// <summary>
    /// Initialize information about command, like command name, description, list of options, etc.
    /// </summary>
    /// <param name="CommandType"></param>
    /// <param name="CommandName"></param>
    /// <param name="Description"></param>
    /// <param name="Nsfw"></param>
    /// <param name="Options"></param>
    public record BotSlashCommandData(SlashCommandType CommandType, string CommandName, string Description, bool Nsfw, BotSlashCommandOption[]? Options = null);
}
