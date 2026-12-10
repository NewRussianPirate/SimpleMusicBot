using System;
using System.IO;

namespace MusicBotBase.Track
{
    /// <summary>
    /// Scans for music media files on local machine and notify when files in specific directories are updated.
    /// </summary>
    public interface ILocalAudioFilesHandler
    {
        /// <summary>
        /// Get array of base music directories.
        /// </summary>
        DirectoryInfo[]? MusicDirectories { get; init; }

        /// <summary>
        /// Get all of the directories which has audio files with specified (<see cref="AudioFilesExtensions"/>) extensions, include nested directories.
        /// </summary>
        DirectoryInfo[]? AllDirectories { get; }

        /// <summary>
        /// Array of extensions of music files.
        /// </summary>
        string[] AudioFilesExtensions { get; init; }

        /// <summary>
        /// Occurs when music cache is updated.
        /// </summary>
        event EventHandler MusicCacheUpdated;

        /// <summary>
        /// Get <see cref="IAudioFilesGrouper"/> instance related to this object.
        /// </summary>
        IAudioFilesGrouper AudioFilesGrouper { get; }

        /// <summary>
        /// Update music cache. Method need to be called when files in music directories has been added/removed/modified.
        /// </summary>
        void UpdateMusicCache();
    }
}
