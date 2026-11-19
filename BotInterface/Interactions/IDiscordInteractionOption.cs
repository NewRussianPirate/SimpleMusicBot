namespace BotInterface.Interactions
{
    public interface IDiscordInteractionOption
    {
        string Name { get; }

        object Value { get; }
    }
}
