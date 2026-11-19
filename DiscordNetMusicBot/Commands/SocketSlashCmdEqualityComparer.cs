using Discord.WebSocket;
using BotInterface.SlashCommands;
using System.Collections;

namespace DiscordNetMusicBot.Commands
{
	public sealed class SocketSlashCommandEqualityComparer : IEqualityComparer
	{
		private static bool Equals(SocketApplicationCommand socketCmd, IBotSlashCommand cmd)
		{
			if (socketCmd != null && cmd != null && socketCmd.Name == cmd.CommandData.CommandName)
				return true;
			return false;
		}

		/// <summary>
		/// Compare <see cref="SocketSlashCommand"/> and <see cref="IBotSlashCommand"/> by command's name.
		/// </summary>
		/// <param name="x"><see cref="SocketApplicationCommand"/>argument.</param>
		/// <param name="y"><see cref="IBotSlashCommand"/> argument.</param>
		/// <exception cref="ArgumentException">First argument wasn't a <see cref="SocketApplicationCommand"/> or 2nd arg wasn't a <see cref="IBotSlashCommand"/>.</exception>
		public new bool Equals(object? x, object? y)
		{
			if (x == null && y == null)
				return true;
			if (y is not IBotSlashCommand cmd)
				throw new ArgumentException($"{nameof(y)} should be {nameof(IBotSlashCommand)}.");
			if (x is SocketApplicationCommand appSocketCmd)
				return Equals(appSocketCmd, cmd);
			throw new ArgumentException($"{nameof(x)} should be {nameof(SocketSlashCommand)} or {nameof(SocketApplicationCommand)}.");
		}

		public int GetHashCode(object obj) => obj.GetHashCode();
	}
}
