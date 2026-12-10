using System.Collections.Generic;
using System.Linq;
using System.Text;
using BotInterface.Interactions;
using BotInterface.SoundPlayer;

namespace MusicBotBase.Utility
{
    public static class IEmbedBuilderExtensions
    {
        public static TEmbed BuildEmbedForPlaylistItems<TEmbedBuilder, TEmbed>(this TEmbedBuilder builder, IPlaylistQueue playlist, uint? color = 0x2ECC71,
            string title = "Playlist:", bool withCurTimestamp = true)
            where TEmbedBuilder : IEmbedBuilder<TEmbed>
        {
            if (playlist.Count == 1)
                return builder.BuildEmbed(title, playlist.First().ToString(), color, withCurTimestamp);

            var sbCap = playlist.Sum(n => n.ToString().Length);
            sbCap = sbCap > DiscordMessageStringBuilderExtensions.MSG_MAX_LENGTH ? DiscordMessageStringBuilderExtensions.MSG_MAX_LENGTH : sbCap;
            StringBuilder sb = new(sbCap);
            int i = 0;
            foreach (var track in playlist)
            {
                if (!sb.AppendDMLine(track.ToString() + $" ({i++})"))
                    break;
            }
            return builder.BuildEmbed(title, sb.ToString(), color, withCurTimestamp);
        }

        public static TEmbed BuildEmbedForTracks<TEmbedBuilder, TEmbed>(this TEmbedBuilder builder, ICollection<ITrack> tracks, uint? color = 0x2ECC71,
            string title = "Playlist:", bool withCurTimestamp = true)
            where TEmbedBuilder : IEmbedBuilder<TEmbed>
        {
            if (tracks.Count == 1)
                return builder.BuildEmbed(title, tracks.First().ToString(), color, withCurTimestamp);

            var sbCap = tracks.Sum(n => n.ToString().Length);
            sbCap = sbCap > DiscordMessageStringBuilderExtensions.MSG_MAX_LENGTH ? DiscordMessageStringBuilderExtensions.MSG_MAX_LENGTH : sbCap;
            StringBuilder sb = new(sbCap);
            foreach (var track in tracks)
            {
                if (!sb.AppendDMLine(track.ToString()))
                    break;
            }
            return builder.BuildEmbed(title, sb.ToString(), color, withCurTimestamp);
        }

        public static TEmbed BuildEmbedForTrack<TEmbedBuilder, TEmbed>(this TEmbedBuilder builder, ITrack track, uint? color = 0x2ECC71,
            string title = "Track:", bool withCurTimestamp = true)
            where TEmbedBuilder : IEmbedBuilder<TEmbed>
            => builder.BuildEmbed(title, track.ToString(), color, withCurTimestamp);
    }
}
