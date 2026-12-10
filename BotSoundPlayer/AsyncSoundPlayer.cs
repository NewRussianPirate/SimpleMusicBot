using BotInterface.SoundPlayer;
using SoundPlayer.Utility;

namespace SoundPlayer
{
	/// <summary>
	/// An implementation of <see cref="IAsyncSoundPlayer"/>. This class is thread-safe.
	/// </summary>
	public sealed class AsyncSoundPlayer : IAsyncSoundPlayer
	{
		private enum AudioStreamCopyCancelType : uint
		{
			None,
			Skip,
			Stop
		}

		private const int STREAM_CANCEL_WAIT_MS = 5000;

		private AtomicFlag _playing = new();

		private volatile AudioStreamCopyCancelType _cancelType;

#if NET8_0_OR_GREATER
		private System.Threading.SemaphoreSlim _audioCancelLock = new(1, 1);
#else
		private object _audioCancelLock = new();
#endif

		private readonly IPlaylistQueue _playlist;

		private AtomicReference<ITrack?> _currentTrack;

		private AtomicReference<CancellationTokenSource> _audioCopyCT = new(new());

		private ManualResetEventSlim _audioCopyCancelEvent = new();

		public IPlaylistQueue Playlist => _playlist;

		/// <summary>
		/// Get <see cref="ITrack"/> that currently playing or will be playing with <see cref="PlayAsync(Stream?, Action?)"/> call.
		/// </summary>
		public ITrack? CurrentTrack
		{
			get => _currentTrack.Value;
			private set => _currentTrack.Value = value;
		}

		/// <summary>
		/// Indicates if player playing music.
		/// </summary>
		public bool Playing
		{
			get => _playing.Value;
			private set => _playing.Value = value;
		}

		private void SetPlayingStateOff()
		{
			CurrentTrack = null;
			Playing = false;
			_audioCopyCancelEvent.Set();
		}

		public async ValueTask<bool> PlayAsync(Stream? output, Func<ITrack, ValueTask>? onNewTrackAsyncCallback = null)
		{
			if (output == null)
				throw new ArgumentNullException(nameof(output));
			if (Playing || Playlist.Empty)
				return false;
			Playing = true;
			while (Playlist.Peek(out var track))
			{
				if (track == null)
				{
					SetPlayingStateOff();
					throw new NullReferenceException("Track is null.");
				}

				try
				{
					CurrentTrack = track;
					using (var audioStream = await track!.OpenAsAnAudioStreamAsync())
					{
						if (onNewTrackAsyncCallback != null)
							await onNewTrackAsyncCallback(track);
						await audioStream.CopyToAsync(output, _audioCopyCT.Value!.Token);
					}
				}

				catch (OperationCanceledException e)
				{
					// This shouldn't happens
					if (!e.CancellationToken.IsCancellationRequested)
					{
						SetPlayingStateOff();
						_audioCopyCT.Value!.Dispose();
						_audioCopyCT.Value = new();
						throw;
					}

#if NET6_0_OR_GREATER
					if (!_audioCopyCT.Value!.TryReset())
					{
						_audioCopyCT.Value.Dispose();
						_audioCopyCT.Value = new();
					}
#else
					_audioCopyCT.Value.Dispose();
					_audioCopyCT.Value = new();
#endif

					var cancelType = _cancelType;
					_cancelType = AudioStreamCopyCancelType.None;
					switch (cancelType)
					{
						case AudioStreamCopyCancelType.Skip:
							{
								Playlist.Dequeue(out var _);
								_audioCopyCancelEvent.Set();
								continue;
							}
						case AudioStreamCopyCancelType.Stop:
							{
								SetPlayingStateOff();
								return true;
							}
					}
				}

				catch
				{
					SetPlayingStateOff();
					throw;
				}

				Playlist.Dequeue(out var _);
			}
			CurrentTrack = null;
			Playing = false;
			return true;

		}

#if NET8_0_OR_GREATER
		public async ValueTask<ITrack?> SkipAsync()
		{
			if (!Playing)
			{
				Playlist.Dequeue(out var ret);
				return ret;
			}
			var track = CurrentTrack;
			try
			{
				await _audioCancelLock.WaitAsync();
				if (_audioCopyCancelEvent.IsSet)
					_audioCopyCancelEvent.Reset();
				_cancelType = AudioStreamCopyCancelType.Skip;
				await _audioCopyCT.Value!.CancelAsync();
				_audioCopyCancelEvent.Wait(STREAM_CANCEL_WAIT_MS);
				_audioCopyCancelEvent.Reset();
			}
			finally
			{
				_audioCancelLock.Release();
			}
			return track;
		}

		public async ValueTask<ITrack?> StopAsync()
		{
			if (!Playing)
				return null;
			var track = CurrentTrack;
			try
			{
				await _audioCancelLock.WaitAsync();
				if (_audioCopyCancelEvent.IsSet)
					_audioCopyCancelEvent.Reset();
				_cancelType = AudioStreamCopyCancelType.Stop;
				await _audioCopyCT.Value!.CancelAsync();
				_audioCopyCancelEvent.Wait(STREAM_CANCEL_WAIT_MS);
				_audioCopyCancelEvent.Reset();
			}
			finally
			{
				_audioCancelLock.Release();
			}
			return track;
		}

#else

		public ValueTask<ITrack?> SkipAsync()
		{
			if (!Playing)
			{
				Playlist.Dequeue(out var ret);
				return new ValueTask<ITrack?>(ret);
			}
			lock (_audioCancelLock)
			{
				_cancelType = AudioStreamCopyCancelType.Skip;
				if (_audioCopyCancelEvent.IsSet)
					_audioCopyCancelEvent.Reset();
				var track = CurrentTrack;
				_audioCopyCT.Value!.Cancel();
				_audioCopyCancelEvent.Wait(STREAM_CANCEL_WAIT_MS);
				_audioCopyCancelEvent.Reset();
				return new ValueTask<ITrack?>(track);
			}
		}

		public ValueTask<ITrack?> StopAsync()
		{
			if (!Playing)
				return new ValueTask<ITrack?>((ITrack?)null);
			lock (_audioCancelLock)
			{
				_cancelType = AudioStreamCopyCancelType.Stop;
				if (_audioCopyCancelEvent.IsSet)
					_audioCopyCancelEvent.Reset();
				var track = CurrentTrack;
				_audioCopyCT.Value!.Cancel();
				_audioCopyCancelEvent.Wait(STREAM_CANCEL_WAIT_MS);
				_audioCopyCancelEvent.Reset();
				return new ValueTask<ITrack?>(track);
			}
		}
#endif

		/// <summary>
		/// Creates a new instance of <see cref="AsyncSoundPlayer"/>.
		/// </summary>
		/// <param name="pl">An <see cref= "IPlaylistQueue"/> instance that must be a thread safe by some way, like a blocking/concurrent collection, etc,
		/// 'cause class itsef doenst provide any additional sync mechanisms for accessing playlist.
		///</param>
		public AsyncSoundPlayer(IPlaylistQueue pl)
		{
			_playlist = pl ?? throw new ArgumentNullException(nameof(pl));
		}

		/// <summary>
		/// BUild <see cref="AsyncSoundPlayer"/> with an empty <see cref="PlaylistQueue"/> as <see cref="IPlaylistQueue"/> instance.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="maxRetryCount"></param>
		public AsyncSoundPlayer() : this(new PlaylistQueue()) { }
	}
}
