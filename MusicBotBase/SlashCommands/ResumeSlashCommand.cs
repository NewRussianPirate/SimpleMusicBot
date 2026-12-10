using System;
using System.Threading.Tasks;
using BotInterface.SlashCommands;
using BotInterface.Interactions;
using Microsoft.Extensions.Logging;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Users;
using BotInterface;
using MusicBotBase.Utility;

namespace MusicBotBase.SlashCommands
{
	public sealed record ResumeSlashCommandData : BotSlashCommandData
	{
		public ResumeSlashCommandData() :
			base(SlashCommandType.Guild, "resume", "Continue playing music if playlist isn't empty.", false)
		{ }
	}

	public sealed class ResumeCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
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
		private readonly ILogger _logger;

		private readonly IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> _playerStatusMessages;
#if NET9_0_OR_GREATER
		private readonly System.Threading.Lock _msgModifyLock = new();
#else
		private readonly object _msgModifyLock = new();
#endif

		public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction)
			=> default;

		public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
		{
			if (interaction.GuildId == null)
			{
				await interaction.RespondAsync("The command was not executed on the server.", ephemeral: true);
				return;
			}

			var guildId = interaction.GuildId.Value;

			if (!interaction.TryGetGuildUser(out var guildUser))
			{
				await interaction.RespondAsync("Failed to get user info on current server :()");
				_logger.LogCritical($"{ToString()}: GuildUser is null.");
				return;
			}

			if (!bot.SoundPlayers.TryGetValue(interaction.GuildId!.Value, out var player))
			{
				// This should never happen btw
				await interaction.RespondAsync("Failed to access sound player.");
				_logger.LogError($"Failed to get sound player related to guild {interaction.GuildId!.Value}.");
				return;
			}

			if (player.Playlist.Empty)
				await interaction.RespondAsync("Playlist is empty.", ephemeral: true);
			else if (player.Playing)
				await interaction.RespondAsync("Player already playing something.", ephemeral: true);
			else
			{
				await interaction.DeferAsync(ephemeral: true);
				if (!guildUser!.TryGetCurrentVoiceChannel(out var voiceChannel))
				{
					await interaction.ModifyRespondAsync("Failed to get the VC where you are. Make sure that you are connected to a voice channel before calling the command.");
					return;
				}

				if (!player.Playlist.Peek(out var track))
				{
					await interaction.RespondAsync("Playlist is empty.", ephemeral: true);
					return;
				}
				var embed = bot.EmbedBuilder.BuildEmbedForTrack<TEmbedBuilder, TEmbed>(track!, Color.DiscordMainBlue, title: "Current track:");
				await interaction.ModifyRespondAsync("Continue playing...", embed);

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
					await DeleteStatusMsgAsync(guildId);
				}
			}
		}

		private async Task DeleteStatusMsgAsync(ulong guildId)
		{
			if (_playerStatusMessages.TryRemoveMessage(guildId, out var statusMsg))
				await statusMsg.DeleteMsgAsync();
			else
				_logger.LogError($"Failed to found player status message after player stops playing music, guild {guildId}");
		}

		public ResumeCommandDispatcher(IBotSlashCommand cmd, ILogger logger,
			IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> playerMsgController) : base(cmd)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_playerStatusMessages = playerMsgController;
		}
	}
}
