using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.State;

namespace CSPracticePlugin.Handlers;

public class SpawnCommandHandler(IMapContext mapContext) : ISpawnCommandHandler
{
	public Dictionary<int, Vector> TSpawnCoordinates { get; set; } = [];
	public Dictionary<int, Vector> CTSpawnCoordinates { get; set; } = [];

	public void TeleportToSpawn(CCSPlayerController player, int selectedSpawn)
	{
		if (player?.IsValid != true) return;

		var vector = GetSpawnVector(player.Team, selectedSpawn);

		if (vector == null)
		{
			player?.PrintToChat($"Invalid spawn number {selectedSpawn}.");
			player?.PrintToChat($"Possible spawns range for map '{mapContext.MapName}': ");
			player?.PrintToChat($"T: {TSpawnCoordinates.Keys.First()}-{TSpawnCoordinates.Keys.Last()}");
			player?.PrintToChat($"CT: {CTSpawnCoordinates.Keys.First()}-{CTSpawnCoordinates.Keys.Last()}");
			return;
		}
		player.PlayerPawn.Value?.Teleport(vector);
		player.PrintToChat($"Teleported to spawn {selectedSpawn}");
	}

	private static Vector? GetSpawnCoordinates(int selectedSpawn, Dictionary<int, Vector> spawns)
	{
		if (!spawns.TryGetValue(selectedSpawn, out var vector)) return null;
		return vector;
	}

	private Vector? GetSpawnVector(CsTeam team, int selectedSpawn)
	{
		Dictionary<int, Vector>? dictionary;

		if (team == CsTeam.Terrorist) dictionary = TSpawnCoordinates;
		else if (team == CsTeam.CounterTerrorist) dictionary = CTSpawnCoordinates;
		else return null;

		return GetSpawnCoordinates(selectedSpawn, dictionary);
	}
}