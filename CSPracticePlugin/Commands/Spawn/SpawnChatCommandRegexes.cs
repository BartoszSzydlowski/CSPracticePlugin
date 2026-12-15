using System.Text.RegularExpressions;

namespace CSPracticePlugin.Commands.Spawn;

/// <summary>Regular expressions used by the spawn commands (<see cref="SpawnChatCommandBase"/>), compiled at build time.</summary>
internal static partial class SpawnChatCommandRegexes
{
	/// <summary>The arguments of ".spawn", ".tspawn" and ".ctspawn": a spawn number of 1 to 3 digits.</summary>
	// [0-9] rather than \d: in .NET \d also matches non-ASCII digits, which int.Parse rejects.
	[GeneratedRegex(@"^(?<number>[0-9]{1,3})$", RegexOptions.CultureInvariant)]
	internal static partial Regex Arguments();
}
