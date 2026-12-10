using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BotInterface;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.Users;
using MusicBotBase.Track;
using MusicBotBase.Utility;

namespace MusicBotBase.SlashCommands
{
	public record PrintDirectoriesSlashCommandData : BotSlashCommandData
	{
		public PrintDirectoriesSlashCommandData() :
			base(SlashCommandType.Guild, "print-dirs", "Print a names and indexes of all of the local directories.", false)
		{ }

		public static readonly PrintDirectoriesSlashCommandData Default = new();
	}

	public class PrintDirectoriesCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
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

		public bool EnumerateDirectoriesOnEveryInteraction { get; set; }

		public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction)
			=> default;

		private void UpdateDirectoriesList()
		{
			var dirGroups = _trackHandler.AudioFilesGrouper.EnumerateAudioFilesInDirectories();

			// there is no audio files
			if (dirGroups == null || dirGroups.Count == 0)
			{
				_embedHeader = _embedContent = null;
				return;
			}

			var dirNamesLength = dirGroups.Sum(n => n.Key.Name.Length);
			// '{dirName} + ({dirIndx}) + {fileName} file(s)'
			var initalCap = (dirNamesLength + 12) * dirGroups.Count;
			StringBuilder sb = new(initalCap);
			bool canAppend = true;
			uint i = 0;
			foreach (var dir in dirGroups)
			{
				canAppend = sb.AppendDMLine($"{dir.Key.Name} ({i++}) - {dir.Value.Count} tracks;");
				if (!canAppend)
					break;
			}
			_embedHeader = dirGroups.Count == 1 ? $"1 directory available:" : $"{dirGroups.Count} directories available:";
			_embedContent = sb.ToString();
		}

		protected virtual void OnMusicCacheUpdated(object? sender, EventArgs? e)
		{
			UpdateDirectoriesList();
		}

		public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
		{
			if (string.IsNullOrEmpty(_embedHeader))
			{
				await interaction.RespondAsync("There is not setuped music directories or any music files in a directories :(", ephemeral: true);
				return;
			}
			else
			{
				TEmbed embed = bot.EmbedBuilder.BuildEmbed(_embedHeader, _embedContent!, Color.DiscordMainBlue);
				await interaction.RespondAsync(embed, ephemeral: true);
			}

		}

		public PrintDirectoriesCommandDispatcher(IBotSlashCommand command, ILocalAudioFilesHandler trackHandler) : base(command)
		{
			_trackHandler = trackHandler ?? throw new ArgumentNullException(nameof(trackHandler));
			_trackHandler.MusicCacheUpdated += OnMusicCacheUpdated;
			UpdateDirectoriesList();
		}
	}
}
