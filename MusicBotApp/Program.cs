using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MusicBotApplicationBuilder.CliArgs;
using MusicBotApplicationBuilder.Configuration;

namespace MusicBotApp;

class Program
{
	private const string DIR_CONFIG_PATH = "BotConfig";
	private const string CONFIG_NAME = "config.toml";
	private static readonly string CONFIG_NAME_FULL = Path.Combine(DIR_CONFIG_PATH, CONFIG_NAME);

	private const string BOT_LOGGER_NAME = "DiscordMusicBot";

	static async Task Main(string[] args)
	{
		HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
		builder.Configuration.Sources.Clear();
		var cfgBuilder = builder.Configuration.AddTomlFile(AppDomain.CurrentDomain.BaseDirectory + CONFIG_NAME_FULL, optional: false, reloadOnChange: false);
		builder.AddBotConfigOptions();

		builder.Services.AddSingleton<ILogger>(LoggerFactory.Create(n => n.AddConsole()).CreateLogger(BOT_LOGGER_NAME))
		.AddDefaultCliArgs(n => new CliArgsManager(args, n.GetRequiredService<IEnumerable<ICliArg>>()));

#if DISCORD_NET_LIB
		MusicBotApp.DiscordNet.AppConfigurator.BotConfigurator.ConfigureBotServices(builder);
#endif

#if !DEBUG
		try
		{
			var host = builder.Build();
			await host.Services.GetRequiredService<ICliArgsManager>().ProcessArgs();
			await host.RunAsync();
		}
		catch (Exception e)
		{
			Console.WriteLine($"Failed to build app services. Exception: {e}");
			Console.ReadKey();
			Environment.Exit(-1);
		}
#else
		var host = builder.Build();
		await host.Services.GetRequiredService<ICliArgsManager>().ProcessArgs();
		await host.RunAsync();
#endif
	}
}
