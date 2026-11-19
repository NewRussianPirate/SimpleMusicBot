namespace BotInterface.Interactions
{
    /// <summary>
    /// Data of interaction.
    /// </summary>
    public interface IDiscordInteractionData
    {
        string CommandName { get; }

        ulong CommandId { get; }
    }
}
