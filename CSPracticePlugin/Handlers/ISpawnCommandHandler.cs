using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

namespace CSPracticePlugin.Handlers;

public interface ISpawnCommandHandler
{
	Dictionary<int, Vector> TSpawnCoordinates { get; set; }
	Dictionary<int, Vector> CTSpawnCoordinates { get; set; }

	/// <summary>The spawn's position for the team, or null when the team has no such spawn on this map.</summary>
	Vector? GetSpawn(CsTeam team, int spawnNumber);

	/// <summary>Teleports the player to spawn <paramref name="spawnNumber"/> of <paramref name="team"/>, or tells them why not.</summary>
	void TeleportToSpawn(CCSPlayerController player, CsTeam team, int spawnNumber);
}