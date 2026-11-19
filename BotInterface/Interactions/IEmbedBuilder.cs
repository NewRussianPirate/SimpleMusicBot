using System.Text;
using BotInterface.SoundPlayer;

namespace BotInterface.Interactions
{
    /// <summary>
    /// Represents a builder for Discord's Embed message property.
    /// </summary>
    public interface IEmbedBuilder<TEmbed>
    {
        TEmbed BuildEmbed(string title, string description, Color? color = null, bool withCurrentTimestamp = false);
    }

    public static class IEmbedBuilderExtensions
    {
        private const int MAX_DESC_LENGTH = 4096;

        public static TEmbed BuildEmbedForPlaylistItems<TEmbedBuilder, TEmbed>(this TEmbedBuilder builder, IPlaylistQueue playlist, uint? color = 0x2ECC71,
            string title = "Playlist:", bool withCurTimestamp = true)
            where TEmbedBuilder : IEmbedBuilder<TEmbed>
        {
            if (playlist.Count == 1)
                return builder.BuildEmbed(title, playlist.First().ToString(), color, withCurTimestamp);

            StringBuilder sb = new(playlist.Count * 20);
            foreach (var track in playlist)
            {
                sb.AppendLine(track.ToString());
                if (sb.Length >= MAX_DESC_LENGTH)
                {
                    sb.Remove(MAX_DESC_LENGTH - 1, sb.Length - MAX_DESC_LENGTH);
                    break;
                }
            }
            return builder.BuildEmbed(title, sb.ToString(), color, withCurTimestamp);
        }

        public static TEmbed BuildEmbedForTracks<TEmbedBuilder, TEmbed>(this TEmbedBuilder builder, ICollection<ITrack> tracks, uint? color = 0x2ECC71,
            string title = "Playlist:", bool withCurTimestamp = true)
            where TEmbedBuilder : IEmbedBuilder<TEmbed>
        {
            if (tracks.Count == 1)
                return builder.BuildEmbed(title, tracks.First().ToString(), color, withCurTimestamp);

            StringBuilder sb = new(tracks.Count * 20);
            foreach (var track in tracks)
            {
                sb.AppendLine(track.ToString());
                if (sb.Length >= MAX_DESC_LENGTH)
                {
                    sb.Remove(MAX_DESC_LENGTH - 1, sb.Length - MAX_DESC_LENGTH);
                    break;
                }
            }
            return builder.BuildEmbed(title, sb.ToString(), color, withCurTimestamp);
        }

        public static TEmbed BuildEmbedForTrack<TEmbedBuilder, TEmbed>(this TEmbedBuilder builder, ITrack track, uint? color = 0x2ECC71,
            string title = "Track:", bool withCurTimestamp = true)
            where TEmbedBuilder : IEmbedBuilder<TEmbed>
            => builder.BuildEmbed(title, track.ToString(), color, withCurTimestamp);
    }
}
