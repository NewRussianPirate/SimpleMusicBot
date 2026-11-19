using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using MusicBotBase.Models.YtDlp;

namespace MusicBotBase.Utility.YtDlp
{
    public sealed class YtDlpAsyncTrackInfoExtractor : YtDlpAsyncTrackInfoExtractorBase<MediaInfoJson, PlaylistItemInfoJson>
    {
        public YtDlpAsyncTrackInfoExtractor(IYtDlpProcessFactory processFactory) : base(processFactory) { }

        protected override async ValueTask<MediaInfoJson> GetMediaInfoInternal(Process ytDlp)
        {
            var stdio = ytDlp.StandardOutput;
            var json = await stdio.ReadToEndAsync();
            return JsonSerializer.Deserialize<MediaInfoJson>(json);
        }

        protected override async ValueTask<PlaylistItemInfoJson> GetPlaylistInfoInternal(Process ytDlp)
        {
            var stdio = ytDlp.StandardOutput;
            var stdioStr = await stdio.ReadToEndAsync();
            var res = JsonSerializer.Deserialize<PlaylistItemInfoJson>(stdioStr);
            if (string.IsNullOrEmpty(res.Type) || res.Type != "playlist")
                throw new System.IO.InvalidDataException("Given url doesn't contain playlist.");
            return res;
        }
    }
}
