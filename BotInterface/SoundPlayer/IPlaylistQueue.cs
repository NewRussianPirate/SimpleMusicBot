namespace BotInterface.SoundPlayer
{
    /// <summary>
    /// Represents playlist for <see cref="IAsyncSoundPlayer"/>. Access to this object should be synchronized, for example eather
    /// as blocking collection, eather as concurrent collection.
    /// </summary>
    public interface IPlaylistQueue : IReadOnlyCollection<ITrack>
    {
        public void AddTrack(ITrack track);

        public int Count { get; }

        public bool Empty { get; }

        public bool Dequeue(out ITrack? track);

        public bool Peek(out ITrack? track);

        public void Clear();
    }

    public interface IPlaylist<out T> : IPlaylistQueue where T : ITrack { }
}
