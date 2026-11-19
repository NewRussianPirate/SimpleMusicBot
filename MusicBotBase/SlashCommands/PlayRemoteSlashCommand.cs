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
using BotInterface.SoundPlayer;
using BotInterface.Users;
using Microsoft.Extensions.Logging;
using MusicBotBase.Track;

namespace MusicBotBase.SlashCommands
{
	public record PlayRemoteCommandData : BotSlashCommandData
	{
		public const string GROUP_PLAYLIST = "pl";
		public const string GROUP_URL_DESC = "Input playlist url:";
		public const string OPTION_URL = "url";
		public const string OPTION_PLAYLIST_SEPARATE = "-p";
		public const string OPTION_PLAYLIST_SEPARATE_DESC = "Extract info from all playlist's media and add every item as separate track.";
		public const string OPTION_PLAYLIST_SINGLE = "-ps";
		public const string OPTION_PLAYLIST_SINGLE_DESC = "Add the whole playlist as a single track.";
		public const string OPTION_PLAYLIST_SEPARATE_VALUE = "url";
		public const string OPTION_PLAYLIST_SINGLE_VALUE = "url";
		public const string GROUP_SINGLE = "single";
		public const string GROUP_SINGLE_DESC = "Add 1 track to the playlist, even if link is a playlist.";


		public PlayRemoteCommandData(SlashCommandType CommandType = SlashCommandType.Guild) :
			base(CommandType, "play-r", "Play remote audio track from a web site.", false, null)
		{
			Options = new BotSlashCommandOption[2];

			var playlistGroupOption = new BotSlashCommandOption[]
			{
				new(OPTION_PLAYLIST_SEPARATE, OPTION_PLAYLIST_SEPARATE_DESC, ApplicationCommandOptionType.SubCommand, false, false, new BotSlashCommandOption[]
				{
					new(OPTION_PLAYLIST_SEPARATE_VALUE, "Url of a playlist", ApplicationCommandOptionType.String, false, true),
				}),
				new(OPTION_PLAYLIST_SINGLE, OPTION_PLAYLIST_SINGLE_DESC, ApplicationCommandOptionType.SubCommand, false, false, new BotSlashCommandOption[]
				{
					new(OPTION_PLAYLIST_SINGLE_VALUE, "Url of a playlist", ApplicationCommandOptionType.String, false, true),
				})
			};

			var groupPlaylistOp = new BotSlashCommandOption(GROUP_PLAYLIST, GROUP_URL_DESC, ApplicationCommandOptionType.SubCommandGroup, false, false, playlistGroupOption);

			var groupSingle = new BotSlashCommandOption(GROUP_SINGLE, GROUP_SINGLE_DESC, ApplicationCommandOptionType.SubCommand, false, false,
				new BotSlashCommandOption[1] { new BotSlashCommandOption(OPTION_URL, "Url", ApplicationCommandOptionType.String, false, true) });

			Options[0] = groupPlaylistOp;
			Options[1] = groupSingle;
		}
	}

	public class PlayRemoteDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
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
		/// <summary>
		/// Maximum character in embed descriprion.
		/// </summary>
		protected const int MAX_DESC_CHAR = 4096;

		protected readonly IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> _playerStatusMessages;

		protected readonly ILogger _logger;

		protected readonly IRemoteTrackCreator _trackCreator;

		protected async Task<bool> TryCreateRemoteTrackAndAddItToPlaylist(string url, TSlashInteraction interaction, IAsyncSoundPlayer player)
		{
			try
			{
				var track = await _trackCreator.CreateTrackFromUrlAsync(url);
			}
			catch (Exception e)
			{
				await interaction.ModifyRespondAsync("Failed to add track to the playlist :(");
				_logger.LogError($"Failed to create a remote track. Exception: {e}");
				return false;
			}
			return true;
			throw new NotImplementedException();
		}

		public PlayRemoteDispatcher(IBotSlashCommand command, ILogger logger, IRemoteTrackCreator remoteTrackCreator,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> soundPlayerStatusMessagesController) : base(command)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_trackCreator = remoteTrackCreator ?? throw new ArgumentNullException(nameof(remoteTrackCreator));
			_playerStatusMessages = soundPlayerStatusMessagesController ?? throw new ArgumentNullException(nameof(soundPlayerStatusMessagesController));
		}

		public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction) => default;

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

			if (!bot.SoundPlayers.TryGetValue(guildId, out var player))
			{
				await interaction.ModifyRespondAsync("Failed to get sound player related to this server :(");
				_logger.LogCritical($"Failed to load sound player for guild id {guildId} for interaction " +
					$"\"{nameof(PlayLocalCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
					TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>)}\".");
				return;
			}

			await interaction.DeferAsync(ephemeral: true);

			var topStatedOption = interaction.Data.Options.First();

			string addedTracksInfo = string.Empty;
			uint addedTracksCount = 0;

			switch (topStatedOption.Name)
			{
				case PlayRemoteCommandData.GROUP_SINGLE:
					{
						try
						{
							var track = await _trackCreator.CreateTrackFromUrlAsync((string)topStatedOption.Options.First().Value);
							player.Playlist.AddTrack(track);
							addedTracksInfo = track.ToString();
							addedTracksCount = 1;
						}
						catch (Exception e)
						{
							await interaction.ModifyRespondAsync("Failed to add track to the playlist :(");
							_logger.LogError($"Failed to create a remote track. Exception: {e}");
							return;
						}
						break;
					}

				case PlayRemoteCommandData.GROUP_PLAYLIST:
					{
						var playlistOp = topStatedOption.Options.FirstOrDefault();
						if (playlistOp == null)
						{
							await interaction.ModifyRespondAsync("Failed to dispatch command with current option :(");
							_logger.LogError($"Wrong argument for {topStatedOption.Name}");
							return;
						}

						string url;
						try
						{
							url = (string)playlistOp.Options.FirstOrDefault().Value;
							if (url == null)
							{
								await interaction.ModifyRespondAsync("Failed to get url:(");
								_logger.LogError("Failed to unbox string url value from playlist option.");
								return;
							}
							if (!Uri.IsWellFormedUriString(url, UriKind.RelativeOrAbsolute))
							{
								await interaction.RespondAsync("Invalid url.");
								return;
							}
						}
						catch (Exception e)
						{
							await interaction.ModifyRespondAsync("Failed to get url :(");
							_logger.LogError($"Failed to get url from {ToString()} interaction, playlist group. Exception: {e}");
							return;
						}

						switch (playlistOp.Name)
						{
							case PlayRemoteCommandData.OPTION_PLAYLIST_SEPARATE:
								{
									IReadOnlyList<IRemoteTrack> tracks;
									try
									{
										tracks = await _trackCreator.CreateTracksFromPlaylistAsync(url);
									}
									catch (InvalidDataException)
									{
										await interaction.RespondAsync("Given url doesn't contains a playlist.");
										return;
									}
									catch (Exception e)
									{
										await interaction.RespondAsync("Failed to extract playlist info from the given url :(");
										_logger.LogError($"Can't extract playlist info from a given url. Exception: {e}");
										return;
									}
									addedTracksCount = (uint)tracks.Count();
									StringBuilder sb = new(((int)addedTracksCount * 30));
									bool shouldAddToSb = true;
									foreach (var track in tracks)
									{
										// Check for discord msg limit:
										if (shouldAddToSb)
										{
											sb.AppendLine(track.ToString());
											if (sb.Length >= MAX_DESC_CHAR)
											{
												shouldAddToSb = false;
												sb.Remove(MAX_DESC_CHAR - 1, sb.Length - MAX_DESC_CHAR);
											}
										}
										player.Playlist.AddTrack(track);
									}
									addedTracksInfo = sb.ToString();
									break;
								}

							case PlayRemoteCommandData.OPTION_PLAYLIST_SINGLE:
								{
									IRemoteTrack track;
									try
									{
										track = await _trackCreator.CreateTrackFromPlaylistAsync(url);
									}
									catch (InvalidDataException)
									{
										await interaction.RespondAsync("Given url doesn't contains a playlist.");
										return;
									}
									catch(Exception e)
									{
										await interaction.RespondAsync("Failed to extract playlist info from the given url :(");
										_logger.LogError($"Can't extract playlist info from a given url. Exception: {e}");
										return;
									}
									addedTracksInfo = track!.ToString();
									player.Playlist.AddTrack(track);
									addedTracksCount = 1;
									break;
								}
						}
						break;
					}
			}

			var embed = addedTracksCount > 1 ? bot.EmbedBuilder.BuildEmbed($"Added {addedTracksCount} tracks:", addedTracksInfo, BotInterface.Color.Green, true) :
				bot.EmbedBuilder.BuildEmbed($"Added {addedTracksCount} track:", addedTracksInfo, BotInterface.Color.Green, true);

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
								(guildId, _logger, bot.EmbedBuilder, channel!, _playerStatusMessages);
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
	}
}

