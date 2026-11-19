namespace BotInterface.SoundPlayer
{
    /// <summary>
    /// Represents sound player for discord music bot.
    /// </summary>
    public interface IAsyncSoundPlayer
    {
        /// <summary>
        /// Get playlist of current sound player.
        /// </summary>
        public IPlaylistQueue Playlist { get; }

        /// <summary>
        /// Get <see cref="ITrack"/> that was started playing.
        /// </summary>
        public ITrack? CurrentTrack { get; }

        /// <summary>
        /// Play content of <see cref="Playlist"/>.
        /// </summary>
        /// <param name="dest">Destination stream.</param>
        /// <param name="onNewTrackAsyncCallback">Callback that will be executed when player startin playing a new track.</param>
        /// <returns>False if playing not started, true otherwise.</returns>
        public ValueTask<bool> PlayAsync(Stream? dest, Func<ITrack, ValueTask>? onNewTrackAsyncCallback = null);

        /// <summary>
        /// Skip the currently playing <see cref="ITrack"/> track.
        /// </summary>
        /// <returns><see cref="ITrack"/> that was skipped. Null if nothing player didn't play anything.</returns>
        public ValueTask<ITrack?> SkipAsync();

        /// <summary>
        /// Stop playing process.
        /// </summary>
        /// <returns><see cref="ITrack"/> that was stopped or null if player wasn't played anything.</returns>
        public ValueTask<ITrack?> StopAsync();

        /// <summary>
        /// Check if <see cref="IAsyncSoundPlayer"/> currently plays any of <see cref="ITrack"/> from <see cref="IPlaylistQueue"/>.
        /// </summary>
        public bool Playing { get; }
    }
}
