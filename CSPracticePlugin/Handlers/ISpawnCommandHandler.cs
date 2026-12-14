using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

namespace CSPracticePlugin.Handlers;

public interface ISpawnCommandHandler
{
	Dictionary<int, Vector> TSpawnCoordinates { get; set; }
	Dictionary<int, Vector> CTSpawnCoordinates { get; set; }
	string MapName { get; set; }

	void TeleportToSpawn(CCSPlayerController player, int spawnNumber);
}