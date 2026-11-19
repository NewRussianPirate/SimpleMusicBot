using BotInterface.Channels;
using BotInterface.Message;
using Discord;
using DiscordNetMusicBot.Message;
using DiscordNetMusicBot.Users;
using DiscordNetMusicBot.Utility;
using BAC = BotInterface.Channels;
using BAM = BotInterface.Message;

namespace DiscordNetMusicBot.Channels
{
	public readonly struct DiscordNetChannel : IChannel<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>
	{
		private readonly IMessageChannel _ch;

		public async Task<BAM.IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> SendMsgAsync(string msg, Embed? embed = null)
		{
			var m = await _ch.SendMessageAsync(msg, embed: embed);
			return new DiscordNetMessage(m);
		}

		public async Task<BAM.IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> SendMsgAsync(Embed embed)
		{
			var m = await _ch.SendMessageAsync(embed: embed);
			return new DiscordNetMessage(m);
		}

		public async Task<BAM.IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(ulong msgId, Action<MessageProperties> msgProperties)
		{
			var m = await _ch.ModifyMessageAsync(msgId, msgProperties);
			return new DiscordNetMessage(m);
		}

		public Task DeleteMsgAsync(ulong msgId) => _ch.DeleteMessageAsync(msgId);

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(ulong msgId, string message, Embed? embed = null)
		{
			var m = await _ch.ModifyMessageAsync(msgId, (n) =>
			{
				n.Content = message;
				n.Embed = embed;
			});
			return new DiscordNetMessage(m);
		}

		public BAC.ChannelType Type => BotAbstractionsEnumConverter.ToChannelType(_ch.ChannelType);

		public string ChannelName => _ch.Name;

		public ulong Id => _ch.Id;

		public DiscordNetChannel(IMessageChannel ch) => _ch = ch ?? throw new ArgumentNullException(nameof(ch));
	}
}
