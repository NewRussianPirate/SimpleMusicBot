using System;
using BotInterface.SoundPlayer;
using System.Collections;
using System.Collections.Concurrent;

namespace SoundPlayer
{
    /// <summary>
    /// Represents playlist for <see cref="IAsyncSoundPlayer"/>. This class is thread-safe.
    /// </summary>
    public sealed class PlaylistQueue : IPlaylistQueue
    {
        private ConcurrentQueue<ITrack> _tracks;

        public int Count => _tracks.Count;

        public bool Empty => _tracks.IsEmpty;

        public void AddTrack(ITrack track)
        {
                if(track == null)
                        throw new ArgumentNullException(nameof(track));
                _tracks.Enqueue(track);
        }

        public void Clear() => _tracks.Clear();

        public IEnumerator<ITrack> GetEnumerator() => _tracks.GetEnumerator();

        public bool Dequeue(out ITrack? track) => _tracks.TryDequeue(out track);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public bool Peek(out ITrack? track) => _tracks.TryPeek(out track);

        public PlaylistQueue() => _tracks = new ConcurrentQueue<ITrack>();

        public PlaylistQueue(IEnumerable<ITrack> other) => _tracks = new(other);
    }
}
