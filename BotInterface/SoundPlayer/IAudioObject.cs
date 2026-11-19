namespace BotInterface.SoundPlayer
{
    public interface IAudioObject
    {
        /// <summary>
        /// Try to open audio object as <see cref="Stream"/> that can be copied to discord audio stream.
        /// </summary>
        /// <returns></returns>
        public ValueTask<Stream> OpenAsAnAudioStreamAsync();
    }
}
