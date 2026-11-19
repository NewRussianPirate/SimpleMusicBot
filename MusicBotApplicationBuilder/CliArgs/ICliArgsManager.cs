using System.Collections.Generic;
using System.Threading.Tasks;

namespace MusicBotApplicationBuilder.CliArgs
{
	/// <summary>
	/// Stores and processes <see cref="ICliArg"/> and <see cref="string[]"/> command-line args. 
	/// </summary>
	public interface ICliArgsManager
	{
		/// <summary>
		/// All <see cref="ICliArg"/> available for the application.
		/// </summary>
		IReadOnlyCollection<ICliArg> DefinedArgs { get; }

		/// <summary>
		/// Command-line arguments that was passed during application startup.
		/// </summary>
		IReadOnlyCollection<string> GivenArgs { get; }

		/// <summary>
		/// Process <see cref="DefinedArgs"/> depending on what command-line arguments was passed when app was launched.
		/// </summary>
		ValueTask ProcessArgs();
	}
}
