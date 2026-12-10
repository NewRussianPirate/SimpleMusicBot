namespace BotInterface.SoundPlayer
{
	public interface IRemoteTrack : ITrack
	{
		/// <summary>
		/// An url of a media resource.
		/// </summary>
		string Url { get; }
	}
}
