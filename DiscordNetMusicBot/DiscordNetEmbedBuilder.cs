using Discord;
using BotInterface.Interactions;

namespace DiscordNetMusicBot
{
	public class DiscordNetEmbedBuilder : IEmbedBuilder<Embed>
	{
		public Embed BuildEmbed(string title, string description, BotInterface.Color? color = null, bool withCurrentTimestamp = false)
		{
			var builder = new EmbedBuilder().WithTitle(title).WithDescription(description);
			if (color != null)
				builder.WithColor(new(color!.Value.Value));
			if (withCurrentTimestamp)
				builder.WithCurrentTimestamp();
			return builder.Build();
		}
	}
}
