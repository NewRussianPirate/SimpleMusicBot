namespace BotInterface.Audio
{
	public enum AudioClientConnectionState : byte
	{
		Disconnected,
		Disconnecting,
		Connecting,
		Connected
	}

	public enum AudioAppType
	{
		Music,
		Voice,
		Mixed
	}

	public interface IAudioClient : IDisposable
	{
		uint UdpLatency { get; }

		AudioClientConnectionState ConnectionState { get; }

		ValueTask<Stream> CreateRawDataStreamAsync(AudioAppType type);

		Task DisconnectAsync();

		Task SetSpeakingAsync(bool value);
	}
}
