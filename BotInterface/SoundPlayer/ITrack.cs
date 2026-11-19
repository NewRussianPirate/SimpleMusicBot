namespace BotInterface.SoundPlayer
{
    /// <summary>
    /// Represents audio track that can be used with <see cref="IAsyncSoundPlayer"/>.
    /// </summary>
    public interface ITrack : IAudioObject
    {
        public string Title { get; }

        public TimeSpan Duration { get; }
    }
}
