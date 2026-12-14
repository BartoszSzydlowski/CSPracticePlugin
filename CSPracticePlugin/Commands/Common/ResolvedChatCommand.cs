using System.Text.RegularExpressions;

namespace CSPracticePlugin.Commands.Common;

/// <summary>A chat message matched to a registered command.</summary>
/// <param name="Arguments">The arguments matched against the command's pattern; may be unsuccessful.</param>
public sealed record ResolvedChatCommand(IChatCommand Command, Match Arguments)
{
	public bool ArgumentsValid => Arguments.Success;
}
