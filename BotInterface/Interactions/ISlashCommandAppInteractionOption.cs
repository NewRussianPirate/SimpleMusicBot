namespace BotInterface.Interactions
{
    public interface ISlashCommandAppInteractionOption<TInteractionOption> :
        IDiscordInteractionOption where TInteractionOption : ISlashCommandAppInteractionOption<TInteractionOption>
    {
        IEnumerable<TInteractionOption>? Options { get; }
    }
}
