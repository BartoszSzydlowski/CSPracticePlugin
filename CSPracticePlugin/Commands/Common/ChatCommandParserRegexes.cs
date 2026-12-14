using System.Text.RegularExpressions;

namespace CSPracticePlugin.Commands.Common;

/// <summary>Regular expressions used by <see cref="ChatCommandParser"/>, compiled at build time.</summary>
internal static partial class ChatCommandParserRegexes
{
	/// <summary>".name arguments": the prefix, a command name, then optional arguments after whitespace.</summary>
	[GeneratedRegex(@"^\.(?<name>[a-z0-9_]+)(?:\s+(?<args>.*))?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	internal static partial Regex Command();
}
