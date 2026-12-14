using System.Globalization;
using System.Text.RegularExpressions;
using CounterStrikeSharp.API.Core;
using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.Handlers;

namespace CSPracticePlugin.Commands.Spawn;

/// <summary>".spawn &lt;number&gt;": teleports the player to a spawn of their own team.</summary>
public class SpawnChatCommand(ISpawnCommandHandler spawnCommandHandler) : IChatCommand
{
	public IReadOnlyCollection<string> Names { get; } = ["spawn"];

	public string Usage => ".spawn <number>";

	public Regex ArgumentsPattern => SpawnChatCommandRegexes.Arguments();

	public void Execute(CCSPlayerController player, Match arguments)
	{
		spawnCommandHandler.TeleportToSpawn(player, ParseSpawnNumber(arguments));
	}

	/// <summary>The spawn number from arguments that matched <see cref="ArgumentsPattern"/>.</summary>
	public static int ParseSpawnNumber(Match arguments) =>
		int.Parse(arguments.Groups["number"].ValueSpan, CultureInfo.InvariantCulture);
}
