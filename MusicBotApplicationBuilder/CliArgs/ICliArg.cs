using System.Threading.Tasks;

namespace MusicBotApplicationBuilder.CliArgs
{
	/// <summary>
	/// Represent a cli arg that can be asynchronously processed.
	/// </summary>
	public interface ICliArg
	{
		/// <summary>
		/// Cli command name and aliases. For example ["--help", "--h"], etc. Can't be null and should have at least 1 item.
		/// </summary>
		string[] NameAliases { get; }

		/// <summary>
		/// Command description.
		/// </summary>
		string Description { get; }

		/// <summary>
		/// Do the work of the command.
		/// </summary>
		ValueTask ProcessAsync();
	}
}
