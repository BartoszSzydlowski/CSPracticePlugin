using CounterStrikeSharp.API.Core;

namespace CSPracticePlugin.Commands.Common;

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
