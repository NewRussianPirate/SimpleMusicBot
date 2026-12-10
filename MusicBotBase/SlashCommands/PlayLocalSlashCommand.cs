using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.Users;
using Microsoft.Extensions.Logging;
using MusicBotBase.Track;
using MusicBotBase.Utility;

namespace MusicBotBase.SlashCommands
{
	public record PlayLocalCommandData : BotSlashCommandData
	{
		public const string GROUP_SELECT = "select";
		public const string GROUP_SELECT_DESC = "Choose file or music directory to play:";
		public const string OPTION_DIR = "directory";
		public const string OPTION_DIR_DESC = "Input directory index:";
		public const string OPTION_DIR_VALUE = "directory_index";
		public const string OPTION_FILE = "file";
		public const string OPTION_FILE_DESC = "Input file index:";
		public const string OPTION_FILE_VALUE = "file_index";
		public const string OPTION_ALBUM = "album";
		public const string OPTION_ALBUM_DESC = "Input album index:";
		public const string OPTION_ALBUM_VALUE = "album_index";
		public const string GROUP_ALL = "all";
		public const string GROUP_ALL_DESC = "Play all music files";

		public PlayLocalCommandData(SlashCommandType CommandType = SlashCommandType.Guild) :
			base(CommandType, "play-l", "Play local track from music directory.", false, null)
		{
			Options = new BotSlashCommandOption[2];

			var groupOption = new BotSlashCommandOption[]
			{
				new(OPTION_DIR, OPTION_DIR_DESC, ApplicationCommandOptionType.SubCommand, false, false, new BotSlashCommandOption[]
				{
					new(OPTION_DIR_VALUE, "Index of the music directory", ApplicationCommandOptionType.Integer, true, true),
				}),
				new(OPTION_FILE, OPTION_FILE_DESC, ApplicationCommandOptionType.SubCommand, false, false, new BotSlashCommandOption[]
				{
					new(OPTION_FILE_VALUE, "Index of the music file", ApplicationCommandOptionType.Integer, true, true),
				}),
				new(OPTION_ALBUM, OPTION_ALBUM_DESC, ApplicationCommandOptionType.SubCommand, true, false, new BotSlashCommandOption[]
				{
					new(OPTION_ALBUM_VALUE, "Index of the album", ApplicationCommandOptionType.Integer, true, true),
				})
			};

			var groupSelectOp = new BotSlashCommandOption(GROUP_SELECT, GROUP_ALL_DESC, ApplicationCommandOptionType.SubCommandGroup, false, false, groupOption);

			var groupAllOp = new BotSlashCommandOption(GROUP_ALL, GROUP_ALL_DESC, ApplicationCommandOptionType.SubCommand, false, false);

			Options[0] = groupSelectOp;
			Options[1] = groupAllOp;
		}
	}

	public class PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
		TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :

		SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
		TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>

		where TEmbedBuilder : IEmbedBuilder<TEmbed>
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
		public const sbyte MAX_AUTOCOMPLETE_VARIANTS = 25;

		protected readonly ILogger _logger;

		protected readonly ILocalTrackCreator _trackCreator;

		protected readonly ILocalAudioFilesHandler _trackHandler;

		protected readonly IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> _playerStatusMessages;

		private sbyte _autocompleteEnumMax;

		/// <summary>
		/// An array of <see cref="AutocompleteResult"/> off all albums that been founf in audio directories. This field is volatile.
		/// </summary>
		protected volatile AutocompleteResult[] _albumsAutocompRes;

		/// <summary>
		/// List of audio files, grouped by albums with album's artist(s) name(s). This field is volatile.
		/// </summary>
		protected volatile IReadOnlyList<IReadOnlyList<string>>? _albumsList;

		/// <summary>
		/// <see cref="AutocompleteResult"/> array that represents directories with audio files. This field is volatile.
		/// </summary>
		protected volatile AutocompleteResult[] _dirsAutocompRes;

		/// <summary>
		/// An array of all audio files. This field is volatile.
		/// </summary>
		protected volatile Lazy<IReadOnlyList<string>> _audioFilesPathes;

		/// <summary>
		/// An array of <see cref="AutocompleteResult"/> for all directories with audio files. This field is volatile.
		/// </summary>
		protected volatile AutocompleteResult[] _audioFilesAutocompRes;

		private void UpdateAutocompleteMusicDirs()
		{
			var dirs = _trackHandler.AudioFilesGrouper.EnumerateAudioFilesInDirectories();
			if (dirs == null)
			{
				_dirsAutocompRes = Array.Empty<AutocompleteResult>();
				return;
			}
			var res = new AutocompleteResult[dirs!.Count];
			int i = 0;
			foreach (var dir in dirs)
			{
				res[i] = new AutocompleteResult(dir!.Key.Name + $" - {dir.Value.Count} track(s) - ({i})", i);
				i++;
			}
			_dirsAutocompRes = res;
		}

		private void UpdateAutocompleteMusicFiles()
		{
			if (_albumsList == null || _albumsList.Count == 0)
			{
				_audioFilesAutocompRes = Array.Empty<AutocompleteResult>();
				_audioFilesPathes = new(() => Array.Empty<string>());
				return;
			}

			// Get files from cached albums for "right" order
			_audioFilesPathes = new(() => _albumsList.SelectMany(n => n).ToList());
			var autocompFiles = new AutocompleteResult[_audioFilesPathes.Value.Count];
			for (int i = 0; i < autocompFiles.Length; i++)
				autocompFiles[i] = new(Path.GetFileNameWithoutExtension(_audioFilesPathes.Value[i]) + $" ({i})", i);
			_audioFilesAutocompRes = autocompFiles;
		}

		private void UpdateAlbums()
		{
			var artistsGroup = _trackHandler.AudioFilesGrouper.GroupAlbumsByArtist();
			if (artistsGroup == null || artistsGroup.Count == 0)
			{
				_albumsAutocompRes = Array.Empty<AutocompleteResult>();
				_albumsList = null;
				return;
			}
			_albumsList = artistsGroup.SelectMany(n => n.Value).Select(n => n.Value).ToArray();
			var albumsArr = new AutocompleteResult[artistsGroup.Sum(n => n.Value.Count)];
			int i = 0;
			foreach (var artist in artistsGroup)
			{
				foreach (var album in artist.Value)
				{
					albumsArr[i] = new($"{artist.Key} - {album.Key} - {album.Value.Count} track(s) ({i})", i);
					i++;
				}
			}
			_albumsAutocompRes = albumsArr;
		}

		protected virtual void OnMusicCacheUpdated(object? sender, EventArgs? e)
		{
			UpdateAlbums();
			UpdateAutocompleteMusicDirs();
			UpdateAutocompleteMusicFiles();
		}

		public sbyte AutocompleteEnumMax
		{
			get => _autocompleteEnumMax;
			protected set
			{
				if (value > MAX_AUTOCOMPLETE_VARIANTS)
					throw new ArgumentException($"{MAX_AUTOCOMPLETE_VARIANTS} is a Discord API limit.");
				_autocompleteEnumMax = value;
			}
		}

		public async override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction)
		{
			var curOption = interaction.Data.Options.Where(n => n.Focused).FirstOrDefault();
			if (curOption == null)
			{
				_logger.LogCritical($"Can't get first option of autocomplete options for {this}.");
				await interaction.RespondWEmptyAsync();
				return;
			}

			if (_trackHandler.AllDirectories == null || _trackHandler.AllDirectories.Length == 0)
			{
				await interaction.RespondWEmptyAsync();
				return;
			}

			switch (curOption.Name)
			{
				case PlayLocalCommandData.OPTION_FILE_VALUE:
					{
						if (curOption.Value is string val && !string.IsNullOrEmpty(val))
						{
							await interaction.RespondAsync(_audioFilesAutocompRes.Where(n => n.Name.Contains(val, StringComparison.OrdinalIgnoreCase)).Take(AutocompleteEnumMax));
							return;
						}
						break;
					}

				case PlayLocalCommandData.OPTION_DIR_VALUE:
					{
						if (_dirsAutocompRes != null && curOption.Value is string val && !string.IsNullOrWhiteSpace(val))
						{
							await interaction.RespondAsync(_dirsAutocompRes.Where(n => n.Name.Contains(val, StringComparison.OrdinalIgnoreCase)).Take(AutocompleteEnumMax));
							return;
						}
						break;
					}
				case PlayLocalCommandData.OPTION_ALBUM_VALUE:
					{
						if (_albumsAutocompRes.Length != 0 && curOption.Value is string val && !string.IsNullOrWhiteSpace(val))
						{
							await interaction.RespondAsync(_albumsAutocompRes.Where(n => n.Name.Contains(val, StringComparison.OrdinalIgnoreCase)).Take(AutocompleteEnumMax));
							return;
						}
						break;
					}
				default:
					{
						_logger.LogCritical("Autocompletion for" +
						$"{nameof(PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
						TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>)} ->" +
						$"{curOption.Name} is not implemented.");
						break;
					}
			}
			await interaction.RespondWEmptyAsync();
		}

		public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
		{

			// Check if we are good: this is a guild slash command, options count are valid amd sound player instance actually exists:
			if (!interaction.GuildId.HasValue)
			{
				await interaction.RespondAsync("This interaction should be guild only.", ephemeral: true);
				_logger.LogError($"Interaction \"{interaction}\" should be guild only.");
				return;
			}

			var guildId = interaction.GuildId!.Value;

			if (!interaction.TryGetGuildUser(out var guildUser))
			{
				await interaction.RespondAsync("Failed to get user info on current server :(", ephemeral: true);
				_logger.LogCritical($"{ToString()}: GuildUser is null.");
				return;
			}

			if (interaction.Data.Options!.Count != 1)
			{
				await interaction.RespondAsync($"This command doesn't support {interaction.Data.Options.Count} arguments", ephemeral: true);
				_logger.LogError($"Command {this} does not support {interaction.Data.Options.Count} arguments.");
				return;
			}

			if (_trackHandler.AllDirectories == null || _trackHandler.AllDirectories.Length == 0)
			{
				await interaction.RespondAsync("Sorry, but there is no any music directories specified :(", ephemeral: true);
				_logger.LogError($"There is no music directories specified.");
				return;
			}

			var musicDirs = _trackHandler.AllDirectories;

			await interaction.DeferAsync(ephemeral: true);

			if (!bot.SoundPlayers.TryGetValue(guildId, out var player))
			{
				await interaction.ModifyRespondAsync("Failed to get sound player related to this server :(");
				_logger.LogCritical($"Failed to load sound player for guild id {guildId} for interaction " +
					$"\"{nameof(PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
					TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>)}\".");
				return;
			}

			var topStatedOption = interaction.Data.Options.First();

			string addedTracksInfo = string.Empty;
			uint addedTracksCount = 0;

			// Dispatch current interaction option

			switch (topStatedOption.Name)
			{
				case PlayLocalCommandData.GROUP_ALL:
					{
						if (_audioFilesPathes.Value!.Count == 1)
						{
							var fileName = _audioFilesPathes.Value[0];
							var track = _trackCreator.CreateTrack(fileName);
							player.Playlist.AddTrack(track);
							addedTracksInfo = track.ToString();
							addedTracksCount = 1;
						}
						else
						{
							var sbCap = _audioFilesPathes.Value.Sum(n => n.LastIndexOf('.') - n.LastIndexOf(Path.DirectorySeparatorChar));
							sbCap = sbCap > DiscordMessageStringBuilderExtensions.MSG_MAX_LENGTH ? DiscordMessageStringBuilderExtensions.MSG_MAX_LENGTH : sbCap;
							StringBuilder sb = new(sbCap);
							bool shouldAppend = true;

							foreach (var trackPath in _audioFilesPathes.Value)
							{
								var track = _trackCreator.CreateTrack(trackPath);
								player.Playlist.AddTrack(_trackCreator.CreateTrack(trackPath));
								addedTracksCount++;
								if (shouldAppend && !sb.AppendDMLine(track.ToString()))
									shouldAppend = false;
							}
							addedTracksInfo = sb.ToString();
						}
						break;
					}

				case PlayLocalCommandData.GROUP_SELECT:
					{
						var selectOption = topStatedOption.Options.FirstOrDefault();
						if (selectOption == null)
						{
							_logger.LogError($"Wrong argument for {topStatedOption.Name}");
							await interaction.ModifyRespondAsync("Failed to dispatch command with current option :(");
							return;
						}

						switch (selectOption.Name)
						{
							case PlayLocalCommandData.OPTION_FILE:
								{

									if (selectOption.Options.Where(n => n.Name == PlayLocalCommandData.OPTION_FILE_VALUE).FirstOrDefault()!.Value is not long fileIndx)
									{
										_logger.LogError($"The value of the {topStatedOption.Name} -> {selectOption.Name} is not an int64.");
										await interaction.ModifyRespondAsync("Failed to dispatch command: wrong value type for the subcommand given :(");
										return;
									}

									if (fileIndx < 0 || fileIndx >= _audioFilesPathes.Value.Count)
									{
										await interaction.ModifyRespondAsync("Failed to get file: given file index is out of bounds.");
										return;
									}
									var track = _trackCreator.CreateTrack(_audioFilesPathes.Value[(int)fileIndx]);
									player.Playlist.AddTrack(track);
									addedTracksInfo = track.ToString();
									addedTracksCount = 1;

									break;
								}

							case PlayLocalCommandData.OPTION_DIR:
								{
									if (selectOption.Options.Where(n => n.Name == PlayLocalCommandData.OPTION_DIR_VALUE).FirstOrDefault()!.Value is not long dirIndx)
									{
										_logger.LogError($"The value of the {topStatedOption.Name} -> {selectOption.Name} is not an int64.");
										await interaction.ModifyRespondAsync("Failed to dispatch command: wrong value type for the subcommand given :(");
										return;
									}

									if (dirIndx < 0 || dirIndx > _trackHandler.AllDirectories.Length)
									{
										await interaction.ModifyRespondAsync("Failed to get file: given file index is out of bounds.");
										return;
									}

									StringBuilder sb = new();
									bool canAppend = true;
									foreach (var file in _trackHandler.AudioFilesGrouper.EnumerateAudioFilesInDirectory(_trackHandler.AllDirectories[dirIndx]))
									{
										var track = _trackCreator.CreateTrack(file);
										player.Playlist.AddTrack(track);
										addedTracksCount++;
										if (canAppend && !sb.AppendDMLine(track.ToString()))
											canAppend = false;
									}
									addedTracksInfo = sb.ToString();

									break;
								}

							case PlayLocalCommandData.OPTION_ALBUM:
								{
									if (_albumsList == null)
									{
										await interaction.RespondAsync("Failed to find any music albums :(", ephemeral: true);
										return;
									}
									if (selectOption.Options.Where(n => n.Name == PlayLocalCommandData.OPTION_ALBUM_VALUE).FirstOrDefault()!.Value is not long albIndx)
									{
										_logger.LogError($"The value of the {topStatedOption.Name} -> {selectOption.Name} is not an int64.");
										await interaction.ModifyRespondAsync("Failed to dispatch command: wrong value type for the subcommand given :(");
										return;
									}
									try
									{
										var files = _albumsList[(int)albIndx];
										StringBuilder sb = new(files.Select(n => Path.GetFileNameWithoutExtension(n)).Sum(n => n.Length));
										bool canAppend = true;
										foreach (var file in files)
										{
											if (!File.Exists(file))
												continue;
											try
											{
												var track = _trackCreator.CreateTrack(file);
												player.Playlist.AddTrack(track);
												addedTracksCount++;
												if (canAppend && !sb.AppendDMLine(track.ToString()))
													canAppend = false;
											}
											catch (Exception e)
											{
												_logger.LogError($"Failed to create track from file \"{file}\". Exception: {e}");
												continue;
											}
										}
										addedTracksInfo = sb.ToString();
									}
									catch (IndexOutOfRangeException)
									{
										await interaction.ModifyRespondAsync("Failed to add tracks from album: given album index is out of range.");
										return;
									}
									catch (Exception e)
									{
										await interaction.ModifyRespondAsync("Failed to add tracks from specified album :(");
										_logger.LogError($"Failed to add tracks from album with index {albIndx}. Exception: {e}");
										return;
									}
									break;
								}

							default:
								{
									_logger.LogError($"Wrong argument for {topStatedOption.Name} -> {selectOption.Name}.");
									await interaction.ModifyRespondAsync("Failed to dispatch command with current option :(");
									return;
								}
						}

						break;
					}
			}

			var embed = addedTracksCount > 1 ? bot.EmbedBuilder.BuildEmbed($"Added {addedTracksCount} tracks:", addedTracksInfo, BotInterface.Color.Green, true) :
				bot.EmbedBuilder.BuildEmbed($"Added {addedTracksCount} track:", addedTracksInfo, BotInterface.Color.Green, true);

			// If bot currently not connected to a VC - connect and start playing:
			if (!player.Playing)
			{
				if (!guildUser!.TryGetCurrentVoiceChannel(out var voiceChannel))
				{
					await interaction.ModifyRespondAsync("Failed to get the VC where you are. Make sure that you are connected to a voice channel before calling the command.",
						embed);
					return;
				}
				else
				{
					await interaction.ModifyRespondAsync(embed);
					try
					{
						PlayerTrackChangeAsyncCallback<TEmbed, TEmbedBuilder, TMsgProperties, TChannel, TUser>? newTrackCallback = null;
						if (!interaction.TryGetChannel(out var channel))
							_logger.LogError($"Failed to get channel for the resume interaction on guild {guildId}, interaction id: {interaction.Id}");
						else
							newTrackCallback = new PlayerTrackChangeAsyncCallback<TEmbed, TEmbedBuilder, TMsgProperties, TChannel, TUser>
								(guildId, player.Playlist, _logger, bot.EmbedBuilder, channel!, _playerStatusMessages);
						await VoiceChannelConnectorHelper<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser>.ConnectToVCAndPlayAsync(player, voiceChannel,
							newTrackCallback == null ? null : newTrackCallback.InvokeAsync);
					}
					catch (Exception e)
					{
						await interaction.ModifyRespondAsync("An error occurred during playing :(");
						_logger.LogError($"Failed to play music. Exception {e}; Message: {e.Message}; HelpLink: {e.HelpLink}");
					}
					finally
					{
						if (_playerStatusMessages.TryRemoveMessage(guildId, out var statusMsg))
							await statusMsg.DeleteMsgAsync();
						else
							_logger.LogError($"Failed to found player status message after player stops playing music, guild {guildId}");
					}
				}
			}
			else
				await interaction.ModifyRespondAsync(embed);
		}

#pragma warning disable CS8618
		public PlayLocalCommandDispatcher(IBotSlashCommand command, ILogger logger, ILocalTrackCreator trackCreator, ILocalAudioFilesHandler trackHandler,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> soundPlayerStatusMessagesController,
			sbyte maxAutocompleteVariants = MAX_AUTOCOMPLETE_VARIANTS) : base(command)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_playerStatusMessages = soundPlayerStatusMessagesController ?? throw new ArgumentNullException(nameof(soundPlayerStatusMessagesController));
			_trackCreator = trackCreator ?? throw new ArgumentNullException(nameof(trackCreator));
			_trackHandler = trackHandler ?? throw new ArgumentNullException(nameof(trackHandler));
			_trackHandler.MusicCacheUpdated += OnMusicCacheUpdated;
			AutocompleteEnumMax = maxAutocompleteVariants;
			UpdateAlbums();
			UpdateAutocompleteMusicDirs();
			UpdateAutocompleteMusicFiles();
		}
#pragma warning restore CS8618
	}
}
