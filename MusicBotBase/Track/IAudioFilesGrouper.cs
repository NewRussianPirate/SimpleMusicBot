using System.Collections.Generic;
using System.IO;

namespace MusicBotBase.Track
{
	/// <summary>
	/// Represent a collection of methods that can group audio files by specific criterias.
	/// </summary>
	public interface IAudioFilesGrouper
	{
		/// <summary>
		/// Return a collection of audio files as a dictionary where key is album name and value is a list of pathes to audio files in specific album.
		/// Tracks should be sorted by track number if possible.
		/// </summary>
		/// <returns>Collection of pathes to audio files, sorted by album as <see cref="IReadOnlyList{TKey, TValue}"/>, or <see cref="null"/>
		/// if there is no audio files.</returns>
		IReadOnlyList<KeyValuePair<string, IReadOnlyList<string>>>? GroupByAlbums();

		/// <summary>
		/// Return a collection of audio files as a dictionary where key is album's artist(s) name(s) and value is a list of pathes to audio files in specific album.
		/// Tracks should be sorted by track number if possible.
		/// </summary>
		/// <returns>Collection of pathes to audio files, sorted by album's artist(s) names(s)
		/// as <see cref="IReadOnlyDictionary{TKey, TValue}"/>, or <see cref="null"/> if there is no audio files.</returns>
		IReadOnlyDictionary<string, IReadOnlyList<string>>? GroupByAlbumArtists();

		/// <summary>
		/// Group audio files by albums, then grouping albums by album's artists. Audio files should be sorted by track number if possible.
		/// </summary>
		/// <returns> Outer dictionary key is album's artist(s) name(s), value is dictionary where key is albums, value is list of tracks pathes of this albums.
		/// Returns <see cref="null"/> if there is no audio files.</returns>
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>>? GroupAlbumsByArtist();

		/// <summary>
		/// Group audio files by "top" directories. 
		/// </summary>
		/// <returns><see cref="IReadOnlyDictionary{TKey, TValue}"/> where TKey is <see cref="DirectoryInfo"/> and value is <see cref="IReadOnlyCollection{T}"/>
		/// of string pathes to audio files in specific directory. Returns <see cref="null"/> if there is no audio files.</returns>
		IReadOnlyDictionary<DirectoryInfo, IReadOnlyCollection<string>>? EnumerateAudioFilesInTopDirectories();

		/// <summary>
		/// Group audio files by directories, including sub-directoris. 
		/// </summary>
		/// <returns><see cref="IReadOnlyDictionary{TKey, TValue}"/> where TKey is <see cref="DirectoryInfo"/> and value is <see cref="IReadOnlyCollection{T}"/>
		/// of string pathes to audio files in specific directory. Returns <see cref="null"/> if there is no audio files.</returns>
		IReadOnlyDictionary<DirectoryInfo, IReadOnlyCollection<string>>? EnumerateAudioFilesInDirectories();

		/// <summary>
		/// Enumerate audio files in specified directory.
		/// </summary>
		IEnumerable<string> EnumerateAudioFilesInDirectory(DirectoryInfo directory);

		/// <summary>
		/// Enumerate audio files in specified directory.
		/// </summary>
		IEnumerable<FileInfo> EnumerateAudioFilesInDirectoryAsFileInfo(DirectoryInfo directory);

		/// <summary>
		/// Get audio files pathes. Returns <see cref="null"/> if there is no audio files.
		/// </summary>
		IReadOnlyList<string>? GetAllFilesAsFilePath();

		/// <summary>
		/// Get all audio files as <see cref="FileInfo"/>. Returns <see cref="null"/> if there is no audio files.
		/// </summary>
		IReadOnlyList<FileInfo>? GetAllFilesAsFileInfo();
	}
}
