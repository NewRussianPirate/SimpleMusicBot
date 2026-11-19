using System;
using System.Collections.Generic;
using System.IO;

namespace MusicBotBase.Track
{
    /// <summary>
    /// Scans for music media files on local machine and notify when files in specific directories are updated.
    /// </summary>
    public interface ILocalTrackHandler
    {
        /// <summary>
        /// Get array of base music directories.
        /// </summary>
        DirectoryInfo[]? MusicDirectories { get; init; }

        /// <summary>
        /// Get all of the music directories.
        /// </summary>
        DirectoryInfo[]? AllDirectories { get; }

        /// <summary>
        /// Array of extensions of music files.
        /// </summary>
        string[] MusicFilesExtensions { get; init; }

        /// <summary>
        /// Occurs when music cache is updated.
        /// </summary>
        event EventHandler MusicCacheUpdated;

        /// <summary>
        /// Get collection of all local music in <see cref="MusicDirectories"/> grouped by album.
        /// </summary>
        IReadOnlyDictionary<string, IReadOnlyList<FileInfo>>? GetAllAlbums();

        /// <summary>
        /// Update music cache. Method need to be called when files in music directories has been added/removed/modified.
        /// </summary>
        void UpdateMusicCache();
    }
}
