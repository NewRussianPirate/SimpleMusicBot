using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MusicBotBase.Track
{
	public abstract class AudioFileGrouperBase : IAudioFilesGrouper
	{
		protected readonly ILocalAudioFilesHandler _filesHandler;

		protected IEnumerable<FileInfo> EnumerateFilesInTopDirectories()
		{
			return _filesHandler.AllDirectories.SelectMany(n => n.EnumerateFiles("*", SearchOption.TopDirectoryOnly)).
				Where(n => _filesHandler.AudioFilesExtensions.Contains(n.Extension));
		}

		protected IEnumerable<FileInfo> EnumerateFilesInDirectories()
		{
			return _filesHandler.AllDirectories.SelectMany(n => n.EnumerateFiles("*", SearchOption.AllDirectories)).
				Where(n => _filesHandler.AudioFilesExtensions.Contains(n.Extension));
		}

		protected IEnumerable<FileInfo> EnumerateFilesInTopDirectory(DirectoryInfo dir)
		{
			return dir.EnumerateFiles("*", SearchOption.TopDirectoryOnly).
				Where(n => _filesHandler.AudioFilesExtensions.Contains(n.Extension));
		}

		protected IEnumerable<FileInfo> EnumerateFilesInDirectory(DirectoryInfo dir)
		{
			return dir.EnumerateFiles("*", SearchOption.AllDirectories).
				Where(n => _filesHandler.AudioFilesExtensions.Contains(n.Extension));
		}

		public virtual IReadOnlyDictionary<DirectoryInfo, IReadOnlyCollection<string>>? EnumerateAudioFilesInTopDirectories()
		{
			if (_filesHandler.AllDirectories == null || _filesHandler.AllDirectories.Length == 0)
				return null;

			return _filesHandler.AllDirectories.Where(n => n.EnumerateFiles().Any() == true).
				ToDictionary(k => k,
				v => (IReadOnlyCollection<string>)v.EnumerateFiles()
				.Where(n => _filesHandler.AudioFilesExtensions.Contains(n.Extension)).Select(n => n.FullName).ToList());
		}

		public virtual IReadOnlyDictionary<DirectoryInfo, IReadOnlyCollection<string>>? EnumerateAudioFilesInDirectories()
		{
			if (_filesHandler.AllDirectories == null || _filesHandler.AllDirectories.Length == 0)
				return null;

			return _filesHandler.AllDirectories
				.ToDictionary(k => k,
				v => (IReadOnlyCollection<string>)v.EnumerateFiles("*", SearchOption.AllDirectories)
				.Where(n => _filesHandler.AudioFilesExtensions.Contains(n.Extension)).Select(n => n.FullName).ToList());
		}

		public abstract IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>>? GroupAlbumsByArtist();

		public abstract IReadOnlyDictionary<string, IReadOnlyList<string>>? GroupByAlbumArtists();

		public abstract IReadOnlyList<KeyValuePair<string, IReadOnlyList<string>>>? GroupByAlbums();

		/// <summary>
		/// Get <see cref="IReadOnlyList{T}"/> of audio files pathes with specified extensions <see cref="ILocalAudioFilesHandler.AudioFilesExtensions"/>,
		/// sorted by album's artist => albums => track number.
		/// </summary>
		public virtual IReadOnlyList<string>? GetAllFilesAsFilePath()
		{
			if (_filesHandler.AllDirectories == null || _filesHandler.AllDirectories.Length == 0)
				return null;
			return EnumerateFilesInTopDirectories()
				.Select(n => new ATL.Track(n.FullName))
				.OrderBy(n => n.AlbumArtist)
				.ThenBy(n => n.Album)
				.ThenBy(n => n.TrackNumber)
				.Select(n => n.Path)
				.ToList();
		}

		/// <summary>
		/// Get <see cref="IReadOnlyList{T}"/> of audio files as <see cref="FileInfo"/> with specified extensions <see cref="ILocalAudioFilesHandler.AudioFilesExtensions"/>,
		/// sorted by album's artist => albums => track number.
		/// </summary>
		public virtual IReadOnlyList<FileInfo>? GetAllFilesAsFileInfo()
		{
			if (_filesHandler.AllDirectories == null || _filesHandler.AllDirectories.Length == 0)
				return null;
			return EnumerateFilesInTopDirectories()
				.Select(n => new ATL.Track(n.FullName))
				.OrderBy(n => n.AlbumArtist)
				.ThenBy(n => n.Album)
				.ThenBy(n => n.TrackNumber)
				.Select(n => new FileInfo(n.Path))
				.ToList();
		}

		/// <summary>
		/// Enumerates audio files in directory with specified extensions and orders files by album's artist => albums => track number.
		/// </summary>
		public IEnumerable<string> EnumerateAudioFilesInDirectory(DirectoryInfo directory) =>
			EnumerateFilesInDirectory(directory)
			.Select(n => new ATL.Track(n.FullName))
			.OrderBy(n => n.TrackNumber)
			.ThenBy(n => n.AlbumArtist)
			.ThenBy(n => n.Album)
			.Select(n => n.Path);

		/// <summary>
		/// Enumerates audio files in directory with specified extensions and orders files by album's artist => albums => track number.
		/// </summary>
		public IEnumerable<FileInfo> EnumerateAudioFilesInDirectoryAsFileInfo(DirectoryInfo directory) =>
			EnumerateFilesInDirectory(directory)
			.OrderBy(n => new ATL.Track(n.FullName).TrackNumber)
			.ThenBy(n => new ATL.Track(n.FullName).AlbumArtist)
			.ThenBy(n => new ATL.Track(n.FullName).Album);

		public AudioFileGrouperBase(ILocalAudioFilesHandler audioFilesHandler) =>
			_filesHandler = audioFilesHandler ?? throw new ArgumentNullException(nameof(audioFilesHandler));
	}
}
