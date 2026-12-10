using System;
using System.Text;

namespace MusicBotBase.Utility
{
	/// <summary>
	/// A few helper methods for <see cref="StringBuilder"/> for building Discord messages which disallows to append more than <see cref="MSG_MAX_LENGTH"/> symbols.
	/// </summary>
	public static class DiscordMessageStringBuilderExtensions
	{
		/// <summary>
		/// Max length of discord message.
		/// </summary>
		public const int MSG_MAX_LENGTH = 4096;

		private static bool IsPossibleToAppend(this StringBuilder sb, string str) => sb.Length + str.Length < MSG_MAX_LENGTH;

		private static bool IsPossibleToAppendNewLine(this StringBuilder sb, string str) => (sb.Length + str.Length + Environment.NewLine.Length) < MSG_MAX_LENGTH;

		/// <summary>
		/// Checks if <see cref="StringBuilder.Length"/> of current <see cref="StringBuilder"/> instance is more than <see cref="MSG_MAX_LENGTH"/> and
		/// removes last "superfluous" symbols from the end.
		/// </summary>
		/// <returns>True if length is valid, false otherwise.</returns>
		public static bool CheckDMAndFormatIfNeeded(this StringBuilder sb)
		{
			if (sb.Length > MSG_MAX_LENGTH)
			{
				sb.Remove(MSG_MAX_LENGTH, sb.Length - MSG_MAX_LENGTH);
				return false;
			}
			return true;
		}

		/// <summary>
		/// Call's <see cref="StringBuilder.AppendLine(string)"/> and validates string length for discord message. If <see cref="StringBuilder.Length"/> is more than
		/// <see cref="MSG_MAX_LENGTH"/> "superfluous" symbols from the end will be removed.
		/// </summary>
		/// <returns>True if length is valid, false otherwise.</returns>
		public static bool AppendDMLine(this StringBuilder sb, string line)
		{
			sb.AppendLine(line);
			return sb.CheckDMAndFormatIfNeeded();
		}

		/// <summary>
		/// Call's <see cref="StringBuilder.Append(string)"/> and validates string length for discord message. If <see cref="StringBuilder.Length"/> is more than
		/// <see cref="MSG_MAX_LENGTH"/> "superfluous" symbols from the end will be removed.
		/// </summary>
		/// <returns>True if length is valid, false otherwise.</returns>
		public static bool AppendDM(this StringBuilder sb, string str)
		{
			sb.Append(str);
			return sb.CheckDMAndFormatIfNeeded();
		}

		/// <summary>
		/// Call's <see cref="StringBuilder.AppendFormat(string, object)"/> and validates string length for discord message. If <see cref="StringBuilder.Length"/> is more than
		/// <see cref="MSG_MAX_LENGTH"/> "superfluous" symbols from the end will be removed.
		/// </summary>
		/// <returns>True if length is valid, false otherwise.</returns>
		public static bool AppendDMFormat(this StringBuilder sb, string format, object arg0)
		{
			sb.AppendFormat(format, arg0);
			return sb.CheckDMAndFormatIfNeeded();
		}

		/// <summary>
		/// Call's <see cref="StringBuilder.AppendFormat(string, object)"/> and validates string length for discord message. If <see cref="StringBuilder.Length"/> is more than
		/// <see cref="MSG_MAX_LENGTH"/> "superfluous" symbols from the end will be removed.
		/// </summary>
		/// <returns>True if length is valid, false otherwise.</returns>
		public static bool AppendDMFormat(this StringBuilder sb, string format, params object[] args)
		{
			sb.AppendFormat(format, args);
			return sb.CheckDMAndFormatIfNeeded();
		}
	}
}
