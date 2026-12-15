using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.State;

namespace CSPracticePlugin.Handlers;

public class SpawnCommandHandler(IMapContext mapContext) : ISpawnCommandHandler
{
	public Dictionary<int, Vector> TSpawnCoordinates { get; set; } = [];
	public Dictionary<int, Vector> CTSpawnCoordinates { get; set; } = [];

	public void TeleportToSpawn(CCSPlayerController player, CsTeam team, int spawnNumber)
	{
		if (player?.IsValid != true) return;

		var spawns = GetSpawns(team);
		if (spawns == null)
		{
			player.PrintToChat("You are not in T or CT. Use .tspawn or .ctspawn to pick the team's spawns.");
			return;
		}

		var pawn = player.PlayerPawn.Value;
		if (!player.PawnIsAlive || pawn == null)
		{
			player.PrintToChat("You must be alive to teleport.");
			return;
		}

		var teamName = TeamName(team);
		if (!spawns.TryGetValue(spawnNumber, out var position))
		{
			player.PrintToChat(spawns.Count == 0
				? $"There are no {teamName} spawns for map '{mapContext.MapName}'."
				: $"Invalid {teamName} spawn number {spawnNumber}. {teamName} spawns on map '{mapContext.MapName}': {spawns.Keys.Min()}-{spawns.Keys.Max()}.");
			return;
		}

		pawn.Teleport(position);
		player.PrintToChat($"Teleported to {teamName} spawn {spawnNumber}.");
	}

	public Vector? GetSpawn(CsTeam team, int spawnNumber) =>
		GetSpawns(team)?.GetValueOrDefault(spawnNumber);

	/// <summary>The team's spawns on the current map, or null for a team without spawns (spectators, none).</summary>
	private Dictionary<int, Vector>? GetSpawns(CsTeam team) => team switch
	{
		CsTeam.Terrorist => TSpawnCoordinates,
		CsTeam.CounterTerrorist => CTSpawnCoordinates,
		_ => null,
	};

	private static string TeamName(CsTeam team) => team == CsTeam.Terrorist ? "T" : "CT";
}
