using BotInterface.Roles;
using Discord.WebSocket;

namespace DiscordNetMusicBot.Roles
{
	public class DiscordNetRole : IRole
	{
		protected readonly SocketRole _role;

		public string Name => _role.Name;

		public RoleColors Colors => throw new NotImplementedException();

		public string? Icon => _role.Icon;

		public bool IsMentionable => _role.IsMentionable;

		public ulong Id => _role.Id;

		public bool Equals(IRole? other)
		{
			if (other == null || other is not DiscordNetRole dNetRole)
				return false;
			return _role.CompareTo(dNetRole._role) == 0;
		}

		public DiscordNetRole(SocketRole role) => _role = role ?? throw new ArgumentNullException(nameof(role));
	}
}
