using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MusicBotApplicationBuilder.CliArgs
{
	public class CliArgsManager : ICliArgsManager
	{
		protected readonly HashSet<ICliArg> _definedArgs = new();

		protected readonly HashSet<string> _passedArgs;

		public virtual async ValueTask ProcessArgs()
		{
			foreach (var arg in _passedArgs)
			{
				var cliArg = _definedArgs.FirstOrDefault(n => n.NameAliases.Contains(arg));
				if (cliArg != null)
					await cliArg.ProcessAsync();
			}
		}

		public IReadOnlyCollection<ICliArg> DefinedArgs => _definedArgs;

		public IReadOnlyCollection<string> GivenArgs => _passedArgs;

		private CliArgsManager(string[] args) => _passedArgs = new(args ?? throw new NullReferenceException(nameof(args)));

		public CliArgsManager(string[] args, IEnumerable<ICliArg> definedArgs) : this(args) =>
			_definedArgs = new(definedArgs ?? throw new NullReferenceException(nameof(definedArgs)));

		public CliArgsManager(string[] args, params ICliArg[] definedArgs) : this(args) =>
			_definedArgs = new(definedArgs ?? throw new NullReferenceException(nameof(definedArgs)));

		public CliArgsManager(string[] args, HashSet<ICliArg> definedArgs) : this(args) =>
			_definedArgs = definedArgs ?? throw new NullReferenceException(nameof(definedArgs));
	}
}
