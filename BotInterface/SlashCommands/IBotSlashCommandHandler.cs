namespace BotInterface.SlashCommands
{
    public interface IBotSlashCommandHandler
    {
        /// <summary>
        /// Get <see cref="IEnumerable{IBotSlashCommand}"/> of added commands.
        /// </summary>
        IEnumerable<IBotSlashCommand> Commands { get; }

        void AddCommand(IBotSlashCommand cmd);

        /// <summary>
        /// Delete all application commands of the current discord client.
        /// </summary>
        Task DeleteAllClientCommandsAsync();
    }

    public static class CommandHandlerExtensions
    {
        public static async Task DeleteAllCommandsAsync<T>(this T commandHandler) where T : IBotSlashCommandHandler
        {
            foreach (var cmd in commandHandler.Commands)
                await cmd.DeleteCommandAsync();
        }

        public static async Task RegisterAllCommandsAsync<T>(this T commandHandler) where T : IBotSlashCommandHandler
        {
            foreach (var cmd in commandHandler.Commands)
                await cmd.RegisterCommandAsync();
        }

        public static async Task DeleteAllGlobalCommandsAsync<T>(this T commandHandler) where T : IBotSlashCommandHandler
        {
            foreach (var cmd in commandHandler.Commands)
            {
                if (cmd.CommandData.CommandType == SlashCommandType.Global)
                    await cmd.DeleteCommandAsync();
            }
        }

        public static async Task DeleteAllGuildCommandsAsync<T>(this T commandHandler) where T : IBotSlashCommandHandler
        {
            foreach (var cmd in commandHandler.Commands)
            {
                if (cmd.CommandData.CommandType == SlashCommandType.Guild)
                    await cmd.DeleteCommandAsync();
            }
        }
    }
}
