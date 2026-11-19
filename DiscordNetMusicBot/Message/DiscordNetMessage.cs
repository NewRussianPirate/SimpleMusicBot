using BotInterface.Message;
using Discord;
using DiscordNetMusicBot.Channels;
using DiscordNetMusicBot.Users;

namespace DiscordNetMusicBot.Message
{
	public class DiscordNetMessage : IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>
	{
		private readonly IUserMessage _msg;

		public DiscordNetUser Author => new DiscordNetUser(_msg.Author);

		public string Content => _msg.Content;

		public DateTimeOffset SendTimeStamp => _msg.Timestamp;

		public DateTimeOffset? EditTimestamp => _msg.EditedTimestamp;

		public bool IsEdited => _msg.EditedTimestamp != null;

		public bool IsTTC => _msg.IsTTS;

		public string JumpLink => _msg.GetJumpUrl();

		public uint? Flags => _msg.Flags == null ? null : unchecked((uint)_msg.Flags.Value);

		public ulong Id => _msg.Id;

		public bool IsPinned => _msg.IsPinned;

		public DiscordNetChannel Channel => new DiscordNetChannel(_msg.Channel);

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(string content)
		{
			await _msg.ModifyAsync((n) => n.Content = content);
			return this;
		}

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(Embed embed)
		{
			await _msg.ModifyAsync((n) => n.Embed = embed);
			return this;
		}

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(string content, Embed embed)
		{
			await _msg.ModifyAsync((n) =>
			{
				n.Content = content;
				n.Embed = embed;
			});
			return this;
		}

		public async Task<IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>> ModifyMsgAsync(Action<MessageProperties> props)
		{
			await _msg.ModifyAsync(props);
			return this;
		}

		public async ValueTask PinAsync()
		{
			if (IsPinned)
				return;
			await _msg.PinAsync();
		}

		public async ValueTask UnpinAsync()
		{
			if (IsPinned)
				return;
			await _msg.UnpinAsync();
		}

		public bool Equals(IMessage<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>? other)
		{
			if (other == null)
				return false;
			return other!.Id == Id;
		}

		public Task DeleteMsgAsync() =>
			_msg.DeleteAsync();

		public DiscordNetMessage(IUserMessage msg) => _msg = msg ?? throw new ArgumentNullException(nameof(msg));

	}
}
