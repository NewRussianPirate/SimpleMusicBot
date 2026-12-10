namespace BotInterface.Interactions
{
    /// <summary>
    /// Represents a builder for Discord's Embed message property.
    /// </summary>
    public interface IEmbedBuilder<TEmbed>
    {
        TEmbed BuildEmbed(string title, string description, Color? color = null, bool withCurrentTimestamp = false);
    }
}
