using BotInterface.SlashCommands;
using BotInterface.SoundPlayer;

namespace BotInterface
{
    public interface IBot
    {
        IBotSlashCommandHandler CommandHandler { get; }

        Task StartAsync(CancellationToken cancellationToken = default);

        Task StopAsync(CancellationToken cancellationToken = default);
    }

    public interface IMusicBot : IBot
    {
        /// <summary>
        /// <see cref="AsyncSoundPlayer"/> instance for every server. Key is a guild id.
        /// </summary>
        IReadOnlyDictionary<ulong, IAsyncSoundPlayer> SoundPlayers { get; }

        /// <summary>
        /// Check if bot currenctly connected to any voice channel on specified guild and return if of the channel if so.
        /// </summary>
        /// <param name="guildId">Server id.</param>
        /// <returns>Id of a voice chaneee if bot connected to any. Null otherwise.</returns>
        ValueTask<ulong?> GetVoiceChannelIdAsync(ulong guildId);
    }

    public static class IBotExtensions
    {
        public static async Task RegisterAllCommandsAndExit(this IBot bot)
        {
            if (bot.CommandHandler == null)
                throw new ArgumentNullException(nameof(bot.CommandHandler));
            await bot.StartAsync();
            foreach (var cmd in bot.CommandHandler.Commands)
                await cmd.RegisterCommandAsync();
            await bot.StopAsync();
        }

        public static async Task DeleteAllCommandsAndExitAsync(this IBot bot)
        {
            if (bot.CommandHandler == null)
                throw new ArgumentNullException(nameof(bot.CommandHandler));
            await bot.StartAsync();
            await bot.CommandHandler.DeleteAllClientCommandsAsync();
            await bot.StopAsync();
        }
    }
}
