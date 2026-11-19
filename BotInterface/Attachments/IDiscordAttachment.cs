namespace BotInterface.Attachments
{
	public interface IDiscordAttachment
	{
		/// <summary>
		/// Url of the attachment.
		/// </summary>
		string Url { get; }

		/// <summary>
		/// Filename of the attachment.
		/// </summary>
		string FileName { get; }
	}
}
