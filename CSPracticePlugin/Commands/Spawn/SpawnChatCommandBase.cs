using System.Globalization;
using System.Text.RegularExpressions;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.Handlers;

namespace CSPracticePlugin.Commands.Spawn;

/// <summary>
/// A "&lt;name&gt; &lt;number&gt;" command that teleports the player to a numbered spawn.
/// Subclasses only choose whose spawns: the player's own team or a fixed one.
/// </summary>
public abstract class SpawnChatCommandBase(ISpawnCommandHandler spawnCommandHandler) : IChatCommand
{
	public abstract IReadOnlyCollection<string> Names { get; }

	public string Usage => $".{Names.First()} <number>";

	public Regex ArgumentsPattern => SpawnChatCommandRegexes.Arguments();

	/// <summary>The team whose spawns the command uses, for a player currently in <paramref name="playerTeam"/>.</summary>
	public abstract CsTeam GetSpawnTeam(CsTeam playerTeam);

	public void Execute(CCSPlayerController player, Match arguments)
	{
		spawnCommandHandler.TeleportToSpawn(player, GetSpawnTeam(player.Team), ParseSpawnNumber(arguments));
	}

	/// <summary>The spawn number from arguments that matched <see cref="ArgumentsPattern"/>.</summary>
	public static int ParseSpawnNumber(Match arguments) =>
		int.Parse(arguments.Groups["number"].ValueSpan, CultureInfo.InvariantCulture);
}
