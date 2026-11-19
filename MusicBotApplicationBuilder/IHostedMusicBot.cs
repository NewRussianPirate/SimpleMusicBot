using BotInterface;
using Microsoft.Extensions.Hosting;

namespace MusicBotApplicationBuilder
{
	public interface IHostedMusicBot : IHostedService
	{
		IMusicBot Bot { get; }
	}
}
