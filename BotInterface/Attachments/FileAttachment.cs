namespace BotInterface.Attachments
{
	public class FileAttachment : IDiscordAttachment
	{
		public string Url { get; init; }

		public string FileName { get; init; }

		public readonly Stream File;

		public readonly bool Spoiler;

		public FileAttachment(string url, Stream file, string fileName, bool spoiler)
		{
			if (string.IsNullOrEmpty(url))
				throw new ArgumentNullException(nameof(url));
			Url = url;
			File = file ?? throw new ArgumentNullException(nameof(file));
			FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
			Spoiler = spoiler;
		}
	}
}
