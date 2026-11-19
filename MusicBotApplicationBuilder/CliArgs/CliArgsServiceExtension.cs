using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BotInterface;
using Microsoft.Extensions.DependencyInjection;

namespace MusicBotApplicationBuilder.CliArgs
{
	public static class CliArgsServiceExtension
	{
		private static IMusicBot TryGetMusicBot(IServiceProvider provider)
		{
			var bot = provider.GetService<IMusicBot>();
			if (bot != null)
				return bot;
			var hostedBot = provider.GetService<IHostedMusicBot>();
			if (hostedBot != null)
				return hostedBot.Bot;
			throw new InvalidOperationException($"Failed to get {nameof(IMusicBot)} or {nameof(IHostedMusicBot)} service from service provider.");
		}

		private static IServiceCollection AddDefaultArgs(this IServiceCollection collection)
		{
			collection.AddTransient<IEnumerable<ICliArg>>(n =>
			{
				return new ICliArg[]
				{
					new CliArg(async () =>
						{
							var bot = TryGetMusicBot(n);
							await bot.StartAsync();
							foreach (var cmd in bot.CommandHandler.Commands)
								await cmd.DeleteCommandAsync();
							await bot.StopAsync();
							Console.WriteLine("Commands had been deleted.");
							Environment.Exit(0);
						},  "Remove all commands, that was registered via command handler and exit.", "--rc", "--remove-commands"),
					new CliArg(async () =>
						{
							var bot = TryGetMusicBot(n);
							await bot.StartAsync();
							await bot.CommandHandler.DeleteAllClientCommandsAsync();
							await bot.StopAsync();
							Console.WriteLine("Client's ommands had been deleted.");
							Environment.Exit(0);
						},  "Remove all client's commands and exit.", "--rcc" ),
					new CliArg(() =>
						{
							Console.WriteLine("Available commands:\n");
							var args = n.GetRequiredService<ICliArgsManager>().DefinedArgs;

							foreach (var arg in args)
							{
								if(arg.NameAliases.Length == 1)
									Console.WriteLine($"{arg.NameAliases[0],-5}\t{arg.Description,10}");
								else
								{
									StringBuilder sb = new();
									sb.AppendFormat($"{arg.NameAliases[0],-5} | ");
									for(int i = 1; i < arg.NameAliases.Length - 1; i++)
										sb.Append($"{arg.NameAliases[i]} | ");
									sb.Append($"{arg.NameAliases[arg.NameAliases.Length - 1]}\t");
									sb.Append($"{arg.Description,10}");
									Console.WriteLine(sb.ToString());
								}
							}

							Environment.Exit(0);
							return ValueTask.CompletedTask;
						},  "Show help.", "--help", "--h")
				};
			});
			return collection;
		}

		/// <summary>
		/// Register's <see cref="CliArgsManager"/> and <see cref="IEnumerable{T}"/> of next <see cref="ICliArg"/>
		/// commands: help command (--help), remove bot commands command (--rc) and remove all
		/// bot's client's commands command (--rcc).
		/// </summary>
		public static IServiceCollection AddDefaultCliArgs<TCliArgsManager>(this IServiceCollection collection) where TCliArgsManager : class, ICliArgsManager =>
			collection.AddDefaultArgs().AddSingleton<TCliArgsManager>();

		/// <summary>
		/// Register's <see cref="CliArgsManager"/> and <see cref="IEnumerable{T}"/> of next <see cref="ICliArg"/>
		/// commands: help command (--help), remove bot commands command (--rc) and remove all
		/// bot's client's commands command (--rcc).
		/// </summary>
		public static IServiceCollection AddDefaultCliArgs(this IServiceCollection collection, Func<IServiceProvider, ICliArgsManager> cliArgManagerFactory)
		{
			if (cliArgManagerFactory == null)
				throw new ArgumentNullException(nameof(cliArgManagerFactory));
			collection.AddDefaultArgs()
			.AddSingleton(n => cliArgManagerFactory(n));
			return collection;
		}
	}
}
