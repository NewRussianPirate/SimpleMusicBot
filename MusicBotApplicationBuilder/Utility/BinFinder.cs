using System;
using System.IO;
using System.Runtime.InteropServices;

namespace MusicBotApplicationBuilder.Utility
{
	internal static class BinFinder
	{
		/// <summary>
		/// Try to resolve full binary path in PATH system variable.
		/// <summary
		public static string? TryFindInPATH(string binName)
		{
			string binNameFull;
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && !binName.EndsWith(".exe"))
				binNameFull = binName + ".exe";
			else
				binNameFull = binName;
			foreach (string i in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
			{
				string path = i.Trim();
				if (!string.IsNullOrEmpty(path) && File.Exists(path = Path.Combine(path, binNameFull)))
					return Path.GetFullPath(path);
			}
			return null;
		}
	}
}
