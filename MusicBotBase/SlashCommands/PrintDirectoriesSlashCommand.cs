using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BotInterface;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using BotInterface.Users;
using MusicBotBase.Track;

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
		protected readonly ILocalTrackHandler _trackHandler;

		private string? _directories;

		/// <summary>
		/// String representation of directory list. Can be null. This property is atomic.
		/// </summary>
		protected string? DirectoriesList
		{
			get => Interlocked.CompareExchange(ref _directories, null, null);
			set => Interlocked.Exchange(ref _directories, value);
		}

		public bool EnumerateDirectoriesOnEveryInteraction { get; set; }

		public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction)
			=> default;

		private void UpdateDirectoriesList()
		{
			if (_trackHandler.MusicDirectories == null || _trackHandler.MusicDirectories.Length == 0
				|| _trackHandler.AllDirectories == null || _trackHandler.AllDirectories!.Length == 0)
			{
				DirectoriesList = null;
				return;
			}
			StringBuilder sb = new(_trackHandler.AllDirectories!.Select(n => n.Name).Sum(n => n.Length) + _trackHandler.AllDirectories!.Length * 5);
			for (int i = 0; i < _trackHandler.AllDirectories.Length - 1; i++)
				sb.AppendLine(_trackHandler.AllDirectories[i].Name + $" ({i});");
			sb.Append(_trackHandler.AllDirectories[_trackHandler.AllDirectories.Length - 1].Name + $" ({_trackHandler.AllDirectories.Length - 1});");
			DirectoriesList = sb.ToString();
		}

		protected virtual void OnMusicCacheUpdated(object? sender, EventArgs? e)
		{
			UpdateDirectoriesList();
		}

		public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
		{
			if (string.IsNullOrEmpty(DirectoriesList))
			{
				await interaction.RespondAsync("There is not setuped music directories or any music files in a directories :(", ephemeral: true);
				return;
			}
			else
			{
				TEmbed embed = bot.EmbedBuilder.BuildEmbed("Directories:", DirectoriesList, Color.DiscordMainBlue);
				await interaction.RespondAsync(embed, ephemeral: true);
			}

		}

		public PrintDirectoriesCommandDispatcher(IBotSlashCommand command, ILocalTrackHandler trackHandler) : base(command)
		{
			_trackHandler = trackHandler ?? throw new ArgumentNullException(nameof(trackHandler));
			_trackHandler.MusicCacheUpdated += OnMusicCacheUpdated;
			UpdateDirectoriesList();
		}
	}
}
