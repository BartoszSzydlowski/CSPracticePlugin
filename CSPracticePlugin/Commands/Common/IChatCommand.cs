using System.Text.RegularExpressions;
using CounterStrikeSharp.API.Core;

namespace CSPracticePlugin.Commands.Common;

/// <summary>
/// A chat command such as ".spawn 3". To add a new command, implement this interface
/// and register it in DependencyInjection: the dispatcher picks it up on its own.
/// </summary>
public interface IChatCommand
{
	/// <summary>Names the command answers to, without the prefix, e.g. "spawn".</summary>
	IReadOnlyCollection<string> Names { get; }

	/// <summary>Shown to the player when the arguments do not match <see cref="ArgumentsPattern"/>.</summary>
	string Usage { get; }

	/// <summary>
	/// Pattern the arguments (the text after the name, trimmed) must match.
	/// Anchor it with ^ and $ and use named groups to read the values in <see cref="Execute"/>.
	/// </summary>
	Regex ArgumentsPattern { get; }

	/// <summary>Runs the command. <paramref name="arguments"/> is always a successful match.</summary>
	void Execute(CCSPlayerController player, Match arguments);
}
