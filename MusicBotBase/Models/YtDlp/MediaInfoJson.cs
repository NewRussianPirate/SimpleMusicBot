using System;
using System.Text.Json.Serialization;

namespace MusicBotBase.Models.YtDlp
{
	public readonly struct MediaInfoJson
	{
		[JsonPropertyName("original_url")]
		public readonly string OriginalUrl { get; init; }

		[JsonPropertyName("webpage_url")]
		public readonly string WebpageUrl { get; init; }

		[JsonPropertyName("title")]
		public readonly string Title { get; init; }

		[JsonPropertyName("channel")]
		public readonly string Channel { get; init; }

		[JsonPropertyName("duration_string")]
		public readonly TimeSpan Duration { get; init; }

		public MediaInfoJson(string originalUrl, string webpageUrl, string title, string channel, string duration)
		{
			OriginalUrl = originalUrl;
			WebpageUrl = webpageUrl;
			Title = title;
			Channel = channel;
			Duration = TimeSpan.Parse(duration);
		}

		public MediaInfoJson(string originalUrl, string webpageUrl, string title, string channel, TimeSpan duration)
		{
			OriginalUrl = originalUrl;
			WebpageUrl = webpageUrl;
			Title = title;
			Channel = channel;
			Duration = duration;
		}
	}

	public readonly struct PlaylistEntryJson
	{
		[JsonPropertyName("title")]
		public readonly string Title { get; init; }

		[JsonPropertyName("url")]
		public readonly string Url { get; init; }

		[JsonPropertyName("duration")]
		public readonly int Duration { get; init; }
	}

	public readonly struct PlaylistItemInfoJson
	{
		[JsonPropertyName("title")]
		public readonly string? PlaylistTitle { get; init; }

		[JsonPropertyName("_type")]
		public readonly string Type { get; init; }

		[JsonPropertyName("playlist_count")]
		public readonly int? PlaylistCount { get; init; }

		[JsonPropertyName("entries")]
		public readonly PlaylistEntryJson[]? Entries { get; init; }
	}
}
