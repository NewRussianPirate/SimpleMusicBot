using System;
using System.Linq;
using System.Threading.Tasks;

namespace MusicBotApplicationBuilder.CliArgs
{
	public class CliArg : ICliArg
	{
		protected Func<ValueTask>? Workload { get; init; }

		public string[] NameAliases { get; init; }

		public string Description { get; init; }

		public ValueTask ProcessAsync() => Workload == null ? ValueTask.CompletedTask : Workload();

		public CliArg(Func<ValueTask>? workload, string desc, params string[] nameAliases)
		{
			if (nameAliases.FirstOrDefault(n => string.IsNullOrWhiteSpace(n)) != null)
				throw new ArgumentNullException($"{nameAliases} parameters can't be null, empty or whitespace string.");
			if (string.IsNullOrWhiteSpace(desc))
				throw new ArgumentNullException(desc);
			NameAliases = nameAliases;
			Description = desc;
			Workload = workload;
		}
	}
}
