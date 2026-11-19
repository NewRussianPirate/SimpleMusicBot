using System.Threading;
using System.Threading.Tasks;
using BotInterface;

namespace MusicBotApplicationBuilder
{
	public class HostedMusicBot<TBot> : IHostedMusicBot where TBot : class, IMusicBot
	{
		public TBot MusicBot { get; init; }

		public IMusicBot Bot => MusicBot;

		public Task StartAsync(CancellationToken cancellationToken) =>
			MusicBot.StartAsync(cancellationToken);

		public Task StopAsync(CancellationToken cancellationToken) =>
			MusicBot.StopAsync(cancellationToken);
	}
}
