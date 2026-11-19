namespace BotInterface.SlashCommands
{
    public interface IBotSlashCommandAsyncDispatcher
    {
        public IBotSlashCommand Command { get; }

        public ValueTask DispatchAsync(IBot bot, ushort type, object data);
    }

    public interface IBotSlashCommandAsyncDispatcher<E, in T> : IBotSlashCommandAsyncDispatcher where E : struct, Enum
    {
        public ValueTask DispatchAsync(IBot bot, E type, T data);
    }

    public interface IBotSlashCommandAsyncDispatcher<TBot, E, in T> : IBotSlashCommandAsyncDispatcher<E, T> where TBot : IBot
        where E : struct, Enum
    {
        public ValueTask DispatchAsync(TBot bot, E type, T data);
    }
}
