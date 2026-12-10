using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.Users;
using MusicBotBase.Track;
using MusicBotBase.Utility;

namespace MusicBotBase.SlashCommands
{
	public record PrintAlbumsCommandData : BotSlashCommandData
	{
		public PrintAlbumsCommandData() :
			base(SlashCommandType.Guild, "print-alb", "Print a names and indexes of all of the music albums in local directories.", false)
		{ }

	}

	public class PrintAlbumsCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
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
		protected readonly ILocalAudioFilesHandler _trackHandler;

		protected volatile string? _embedHeader;

		protected volatile string? _embedContent;

		protected virtual void OnMusicCacheUpdated(object sender, EventArgs e)
		{
			UpdateAlbumsInfo();
		}

		protected virtual void UpdateAlbumsInfo()
		{
			var albums0 = _trackHandler.AudioFilesGrouper.GroupByAlbumArtists();
			if (_trackHandler.AllDirectories == null || _trackHandler.AllDirectories.Length == 0)
			{
				_embedHeader = _embedContent = null;
				return;
			}
			var albums = _trackHandler.AudioFilesGrouper.GroupAlbumsByArtist();
			if (albums == null || albums.Count == 0)
			{
				_embedHeader = _embedContent = null;
				return;
			}
			var albumsCount = albums.Sum(n => n.Value.Count);
			var initCap = albums.Count * (albums.Sum(n => n.Value.Count) + 15);
			StringBuilder sb = new(initCap);
			bool canAppend = true;
			int i = 0;
			foreach (var albumArtist in albums)
			{
				canAppend = sb.AppendDMLine($"{albumArtist.Key}:");
				foreach (var album in albumArtist.Value)
				{
					canAppend = sb.AppendDMLine($"{album.Key} - {album.Value.Count} tracks ({i++});");
					if (!canAppend)
						break;
				}
				canAppend = sb.AppendDMLine("----");
				if (!canAppend)
					break;
			}
			_embedHeader = $"Found {albumsCount} album(s):";
			_embedContent = sb.ToString();
		}

		public PrintAlbumsCommandDispatcher(IBotSlashCommand command, ILocalAudioFilesHandler trackHandler) : base(command)
		{
			_trackHandler = trackHandler ?? throw new ArgumentNullException(nameof(trackHandler));
			_trackHandler.MusicCacheUpdated += OnMusicCacheUpdated;
			UpdateAlbumsInfo();
		}

		public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction) => default;

		public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
		{
			if (string.IsNullOrEmpty(_embedHeader))
				await interaction.RespondAsync("Failed to found any albums in audio directories :(", ephemeral: true);
			else
				await interaction.RespondAsync(bot.EmbedBuilder.BuildEmbed(_embedHeader!, _embedContent!, BotInterface.Color.DiscordDarkGrey), ephemeral: true);
		}
	}
}
