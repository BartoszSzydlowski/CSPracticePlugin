using System.Globalization;
using System.Text.RegularExpressions;
using CounterStrikeSharp.API.Core;
using CSPracticePlugin.Handlers;

namespace CSPracticePlugin.Commands.Spawn;

/// <summary>".spawn &lt;number&gt;": teleports the player to a spawn of their own team.</summary>
public partial class SpawnChatCommand(ISpawnCommandHandler spawnCommandHandler) : IChatCommand
{
	public IReadOnlyCollection<string> Names { get; } = ["spawn"];

	public string Usage => ".spawn <number>";

	public Regex ArgumentsPattern => ArgumentsRegex();

	// [0-9] rather than \d: in .NET \d also matches non-ASCII digits, which int.Parse rejects.
	[GeneratedRegex(@"^(?<number>[0-9]{1,3})$", RegexOptions.CultureInvariant)]
	private static partial Regex ArgumentsRegex();

	public void Execute(CCSPlayerController player, Match arguments)
	{
		var spawnNumber = int.Parse(arguments.Groups["number"].ValueSpan, CultureInfo.InvariantCulture);
		spawnCommandHandler.TeleportToSpawn(player, spawnNumber);
	}
}
