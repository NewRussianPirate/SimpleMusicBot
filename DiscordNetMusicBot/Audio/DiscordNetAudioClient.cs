using System.Runtime.CompilerServices;
using BotInterface.Audio;
using Discord.Audio;

namespace DiscordNetMusicBot.Audio
{
	public class DiscordNetAudioClient : BotInterface.Audio.IAudioClient
	{
		protected readonly Discord.Audio.IAudioClient _audioClient;

		public uint UdpLatency => (uint)_audioClient.UdpLatency;

		public AudioClientConnectionState ConnectionState
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get =>
				_audioClient.ConnectionState switch
				{
					Discord.ConnectionState.Connecting => AudioClientConnectionState.Connecting,
					Discord.ConnectionState.Connected => AudioClientConnectionState.Connected,
					Discord.ConnectionState.Disconnected => AudioClientConnectionState.Disconnected,
					Discord.ConnectionState.Disconnecting => AudioClientConnectionState.Disconnecting,
					_ => throw new ArgumentOutOfRangeException(),
				};
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ValueTask<Stream> CreateRawDataStreamAsync(AudioAppType type)
		{
			AudioApplication app = type switch
			{
				AudioAppType.Music => AudioApplication.Music,
				AudioAppType.Mixed => AudioApplication.Mixed,
				AudioAppType.Voice => AudioApplication.Voice,
				_ => throw new ArgumentOutOfRangeException(nameof(type)),
			};
			return new ValueTask<Stream>(_audioClient.CreatePCMStream(app));
		}

		public Task DisconnectAsync()
		{
			_audioClient.Dispose();
			return Task.CompletedTask;
		}

		public void Dispose()
		{
			try
			{
				_audioClient.Dispose();
			}
			catch (ObjectDisposedException) { }
		}

		public Task SetSpeakingAsync(bool value) => _audioClient.SetSpeakingAsync(value);

		public DiscordNetAudioClient(Discord.Audio.IAudioClient client) => _audioClient = client ?? throw new ArgumentNullException(nameof(client));
	}
}
