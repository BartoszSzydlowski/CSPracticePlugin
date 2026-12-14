using System.Text.RegularExpressions;
using CounterStrikeSharp.API.Core;

namespace CSPracticePlugin.Commands;

/// <summary>A chat message matched to a registered command.</summary>
/// <param name="Arguments">The arguments matched against the command's pattern; may be unsuccessful.</param>
public sealed record ResolvedChatCommand(IChatCommand Command, Match Arguments)
{
	public bool ArgumentsValid => Arguments.Success;
}

public interface IChatCommandDispatcher
{
	/// <summary>
	/// Finds the command a chat message calls, without running it.
	/// Returns null when the message is not a registered command.
	/// </summary>
	ResolvedChatCommand? Resolve(string? text);

	/// <summary>
	/// Runs the command the message calls, or shows its usage when the arguments are wrong.
	/// Returns false when the message is not a registered command.
	/// </summary>
	bool TryExecute(CCSPlayerController player, string? text);
}
