namespace BotInterface.Channels
{
    /// <summary>
    /// Discord's channel type.
    /// </summary>
    public enum ChannelType : byte
    {
        /// <summary>
        /// This is a text channel.
        /// </summary>
        Text,
        /// <summary>
        /// This is a voice channel.
        /// </summary>
        Voice,
        /// <summary>
        /// This is a discord message channel.
        /// </summary>
        DM,
        /// <summary>
        /// This is a group channel.
        /// </summary>
        Group,
        /// <summary>
        /// This channel contains a multiple threads.
        /// </summary>
        Media,
    }
}
