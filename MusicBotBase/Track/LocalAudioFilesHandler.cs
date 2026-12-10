using System;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace MusicBotBase.Track
{
	public sealed class LocalAudioFilesHandler : ILocalAudioFilesHandler
	{
		private readonly IAudioFilesGrouper _fileGrouper;

		private readonly ILogger _logger;

		private DirectoryInfo[]? _allDirs;

#if NET9_0_OR_GREATER
		private readonly System.Threading.Lock _sync = new();
#else
		private readonly object _sync = new();
#endif

		public DirectoryInfo[]? MusicDirectories { get; init; }

		public DirectoryInfo[]? AllDirectories
		{
			get
			{
				lock (_sync)
				{
					return _allDirs;
				}
			}
		}

		public string[] AudioFilesExtensions { get; init; }

		public IAudioFilesGrouper AudioFilesGrouper => _fileGrouper;

		public event EventHandler? MusicCacheUpdated;

		public void UpdateMusicCache()
		{
			lock (_sync)
			{
				_allDirs = GetAllDirectories();
			}
			MusicCacheUpdated?.Invoke(this, null);
		}

		private DirectoryInfo[]? GetAllDirectories()
		{
			if (MusicDirectories == null)
				return null;
			return MusicDirectories.SelectMany(n => n.EnumerateDirectories("*", SearchOption.AllDirectories)).
				Where(n =>
				{
					foreach (var file in n.EnumerateFiles("*", SearchOption.AllDirectories))
					{
						if (AudioFilesExtensions.Contains(file.Extension))
							return true;
					}
					return false;
				}).Concat(MusicDirectories)
				.OrderBy(n => n.Name).ToArray();
		}

		public LocalAudioFilesHandler(ILogger logger, IAudioFilesGrouper fileGrouper, DirectoryInfo[]? musicDirs, string[]? musicFilesExtensions = null)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_fileGrouper = fileGrouper ?? throw new ArgumentNullException(nameof(fileGrouper));
			MusicDirectories = musicDirs;
			if (musicFilesExtensions == null || musicFilesExtensions.Length == 0)
				AudioFilesExtensions = new[]
				{
					".mp3",
					".mp4",
					".opus",
					".webm"
				};
			else
				AudioFilesExtensions = musicFilesExtensions;
			_allDirs = GetAllDirectories();
		}

		public LocalAudioFilesHandler(ILogger logger, DirectoryInfo[]? musicDirs, string[]? musicFilesExtensions = null)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_fileGrouper = new AudioFilesGrouper(this);
			MusicDirectories = musicDirs;
			if (musicFilesExtensions == null || musicFilesExtensions.Length == 0)
				AudioFilesExtensions = new[]
				{
							".mp3",
							".mp4",
							".opus",
							".webm"
						};
			else
				AudioFilesExtensions = musicFilesExtensions;
			_allDirs = GetAllDirectories();
		}
	}
}
