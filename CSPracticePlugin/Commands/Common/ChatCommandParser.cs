using System.Text.RegularExpressions;

namespace CSPracticePlugin.Commands.Common;

/// <summary>
/// Splits a chat message into a command name and its arguments, e.g.
/// ".spawn 3" into "spawn" and "3". Knows nothing about particular commands.
/// </summary>
public static partial class ChatCommandParser
{
	public const char Prefix = '.';

	[GeneratedRegex(@"^\.(?<name>[a-z0-9_]+)(?:\s+(?<args>.*))?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex CommandRegex();

	/// <summary>
	/// True when the message is meant as a command (it starts with the prefix),
	/// whether or not such a command exists.
	/// </summary>
	public static bool StartsWithPrefix(string? text) =>
		text?.TrimStart().StartsWith(Prefix) == true;

	public static bool TryParse(string? text, out string name, out string arguments)
	{
		name = string.Empty;
		arguments = string.Empty;

		if (string.IsNullOrWhiteSpace(text))
			return false;

		var match = CommandRegex().Match(text.Trim());
		if (!match.Success)
			return false;

		name = match.Groups["name"].Value;
		arguments = match.Groups["args"].Value.Trim();
		return true;
	}
}
