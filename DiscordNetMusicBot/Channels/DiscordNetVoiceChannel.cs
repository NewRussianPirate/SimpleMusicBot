using BotInterface.Audio;
using BotInterface.Channels;
using DiscordNetMusicBot.Utility;
using Discord;
using DiscordNetMusicBot.Audio;
using DiscordNetMusicBot.Users;
using BotInterface.Message;
using DiscordNetMusicBot.Message;

namespace DiscordNetMusicBot.Channels
{
	public readonly struct DiscordNetVoiceChannel : IVoiceChannel<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>
	{
		private readonly Discord.IVoiceChannel _vc;

		public BotInterface.Channels.ChannelType Type => BotAbstractionsEnumConverter.ToChannelType(_vc.ChannelType);

		public string ChannelName => _vc.Name;

		public ulong Id => _vc.Id;

		public async Task<IAudioClient> ConnectAsync(bool selfMute = false, bool selfDeaf = false)
		{
			var ac = await _vc.ConnectAsync(selfMute: selfMute, selfDeaf: selfDeaf);
			return new DiscordNetAudioClient(ac);
		}

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(ulong msgId, Action<MessageProperties> msgProperties)
		{
			var m = await _vc.ModifyMessageAsync(msgId, msgProperties);
			return new DiscordNetMessage(m);
		}

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> SendMsgAsync(string msg, Embed? embed = null)
		{
			var m = await _vc.SendMessageAsync(msg, embed: embed);
			return new DiscordNetMessage(m);
		}

		public Task DeleteMsgAsync(ulong msgId) => _vc.DeleteMessageAsync(msgId);

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> SendMsgAsync(Embed embed)
		{
			var m = await _vc.SendMessageAsync(embed: embed);
			return new DiscordNetMessage(m);
		}

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(ulong msgId, string message, Embed? embed = null)
		{
			var m = await _vc.ModifyMessageAsync(msgId, (n) =>
			{
				n.Content = message;
				n.Embed = embed;
			});
			return new DiscordNetMessage(m);
		}

		public DiscordNetVoiceChannel(Discord.IVoiceChannel vc) =>
			_vc = vc ?? throw new ArgumentNullException(nameof(vc));
	}
}
