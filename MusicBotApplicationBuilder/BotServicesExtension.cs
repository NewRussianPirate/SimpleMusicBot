using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.Users;
using Microsoft.Extensions.DependencyInjection;
using MusicBotBase;
using MusicBotBase.Track;
using MusicBotApplicationBuilder.Settings;
using MusicBotBase.Utility.YtDlp;
using Microsoft.Extensions.Options;
using MusicBotBase.Utility;
using MusicBotBase.Models.YtDlp;
using System.Linq;
using System.IO;
using Microsoft.Extensions.Logging;
using MusicBotBase.SoundPlayer;
using MusicBotBase.SlashCommands;
using System.Collections.Generic;
using System;
using BotInterface.SlashCommands;

namespace MusicBotApplicationBuilder
{
	public static class ServiceCollectionExtensions
	{
		/// <summary>
		/// Registers base services for music bot, specifically <see cref="ILogger"/>, <see cref="IEmbedBuilder{TEmbed}"/>,
		/// <see cref="IGuildUniqueMessagesController{TEmbed, TMsgProperties, TChannel, TUser}"/>, <see cref="IYtDlpProcessFactory"/>,
		/// <see cref="IAsyncRemoteMediaInfoExtractor{T, TPlaylist}"/>, <see cref="ILocalTrackCreator"/>, <see cref="IRemoteTrackCreator"/>,
		/// <see cref="SlashCommandDispatcherHandler{TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel}"/>,
		/// <see cref="ILocalAudioFilesHandler"/>, <see cref="IRemoteTrackCreator"/> with default implementations. Command dispatchers list shuold be added manually.
		/// </summary>
		/// <param name="spBuilder">If parameter is null, then default <see cref="SoundPlayerBuilder"/> will be added.</param>
		/// <param name="logger">Logger will be ignored if null.</param>
		/// <param name="slashCommandHandlerBuilder">Builder delegate for <see cref="IBotSlashCommandHandler"/>. If not null,
		/// the <see cref="ISlashCommandDispatcherHandler{TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
		/// TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel}"/> service will be requested and
		/// passed to builder as IEnumerable of <see cref="IBotSlashCommand"/>'s.</param>
		public static IServiceCollection RegisterBaseBotServices<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
			TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>(this IServiceCollection services,
				TEmbedBuilder emBuilder,
				IAsyncSoundPlayerBuilder? spBuilder = null,
				ILogger? logger = null,
				Func<IEnumerable<IBotSlashCommand>, IBotSlashCommandHandler>? slashCommandHandlerBuilder = null)

		where TEmbedBuilder : class, IEmbedBuilder<TEmbed>
		where TMusicBot : MusicBot<TMsgProperties, TEmbed, TEmbedBuilder>
		where TSlashInteractionOption : ISlashCommandAppInteractionOption<TSlashInteractionOption>
		where TAutocompOption : IAutocompleteOption
		where TInteractionData : IDiscordAppInteractionData<TSlashInteractionOption>
		where TAutocompInteractionData : IDiscordAppInteractionData<TAutocompOption>
		where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
		where TGuild : IGuild<TEmbed, TMsgProperties, TChannel, TUser>
		where TUser : IUser
		where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser>
		where TGuildUser : IGuildUser<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser>
		where TSlashInteraction : IDiscordSlashCommandInteraction<TSlashInteractionOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>
		where TAutocompleteInteraction : IDiscordAutocompleteInteraction<TAutocompOption, TEmbed, TMsgProperties, TAutocompInteractionData, TChannel,
			TGuild, TUser, TGuildUser, TVoiceChannel>

		{
			if (logger != null)
				services.AddSingleton<ILogger>(logger);

			services.AddSingleton<IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser>,
				GuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser>>();

			// Configure YtDlpProcessFactory for IRemoteTrackCreator impl:
			services.AddSingleton<IYtDlpProcessFactory, YtDlpProcessFactory>(n =>
			{
				var op = n.GetRequiredService<IOptions<YtDlpSettings>>().Value;
				var builder = new YtDlpProcessFactory.YtDlpProcessFactoryBuilder(op.YtDlpPath)
				.WithYtLogin(op.YtLogin)
				.WithYtPassword(op.YtPassword)
				.WithCookiesFromBrowser(op.CookiesFromBrowser)
				.WithDownloader(op.Downloader)
				.WithDownloaderArgs(op.DownloaderArgs);
				if (op.ExtractAudio)
					builder.ExtractAudio();
				return builder.Build();
			});

			services.AddTransient<IAsyncRemoteMediaInfoExtractor<MediaInfoJson, PlaylistItemInfoJson>, YtDlpAsyncTrackInfoExtractor>();

			services.AddSingleton<ILocalTrackCreator, FFmpegLocalTrackCreator>(
				n => new FFmpegLocalTrackCreator(n.GetRequiredService<IOptions<MusicBotSettings>>().Value.FFmpegPath, null));

			services.AddSingleton<ILocalAudioFilesHandler, LocalAudioFilesHandler>(n =>
			{
				var options = n.GetRequiredService<IOptions<MusicBotSettings>>();
				DirectoryInfo[]? dirs = null;
				if (options.Value.MusicDirectories != null && options.Value.MusicDirectories.Length != 0)
					dirs = options.Value.MusicDirectories.Select(n => new DirectoryInfo(n)).ToArray();
				return new LocalAudioFilesHandler(n.GetRequiredService<ILogger>(), dirs, options.Value.MusicFileExtensions);
			});

			services.AddSingleton<IRemoteTrackCreator, YtDlpRemoteTrackCreator>(n =>
			{
				var op = n.GetRequiredService<IOptions<MusicBotSettings>>();
				return new YtDlpRemoteTrackCreator(n.GetRequiredService<IYtDlpProcessFactory>(),
					n.GetRequiredService<IAsyncRemoteMediaInfoExtractor<MediaInfoJson, PlaylistItemInfoJson>>(), op.Value.FFmpegPath);
			});

			if (spBuilder == null)
				services.AddSingleton<IAsyncSoundPlayerBuilder, SoundPlayerBuilder>();
			else
				services.AddSingleton<IAsyncSoundPlayerBuilder>(spBuilder);

			services.AddSingleton<TEmbedBuilder>(emBuilder);

			services.AddSingleton<ISlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
				TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>,
			SlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
				TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>>();

			if (slashCommandHandlerBuilder != null)
				services.AddSingleton(n => slashCommandHandlerBuilder(n.GetRequiredService<ISlashCommandDispatcherHandler<TMusicBot, TEmbedBuilder, TSlashInteraction,
					TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption, TEmbed, TMsgProperties, TInteractionData,
					TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>>().Select(k => k.SlashCommand)));

			return services;
		}
	}
}
