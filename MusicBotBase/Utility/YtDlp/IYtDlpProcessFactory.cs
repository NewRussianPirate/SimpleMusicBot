using System.Diagnostics;

namespace MusicBotBase.Utility.YtDlp
{
    /// <summary>
    /// Factory methods for building <see cref="Process"/> for the <see href="https://github.com/yt-dlp/yt-dlp">yt-dlp</see> interop.
    /// </summary>
    public interface IYtDlpProcessFactory
    {
        string YtDlpPath { get; }

        Process GetMediaStreamToStdio(string url);

        Process GetPlaylistStreamToStdio(string url);

        Process GetMediaInfoToStdio(string url);

        Process GetPlaylistInfoToStdio(string url);
    }
}
