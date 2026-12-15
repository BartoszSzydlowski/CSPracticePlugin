using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Tests.MapProvider.Common;

namespace CSPracticePlugin.Tests.MapProvider.Providers;

[TestClass]
public class AnubisSpawnsTests : BaseSpawnsTest<AnubisSpawnsProvider>
{
	public override string MapName => MapNames.Anubis;

	// Expected positions are the ones in AnubisSpawnsProvider.
	[DataRow(".spawn 1", CsTeam.Terrorist, -128.004028f, -1632f, 55.867554f)]
	[DataRow(".spawn 2", CsTeam.Terrorist, -144f, -1568f, 52.03125f)]
	[DataRow(".spawn 3", CsTeam.Terrorist, -154f, -1503.079956f, 52.03125f)]
	[DataRow(".spawn 4", CsTeam.Terrorist, -192f, -1608f, 52.03125f)]
	[DataRow(".spawn 5", CsTeam.Terrorist, -234f, -1503.079956f, 52.03125f)]
	[DataRow(".spawn 6", CsTeam.Terrorist, -264f, -1560f, 52.03125f)]
	[DataRow(".spawn 7", CsTeam.Terrorist, -304f, -1608f, 52.03125f)]
	[DataRow(".spawn 8", CsTeam.Terrorist, -328f, -1528f, 52.03125f)]
	[DataRow(".spawn 9", CsTeam.Terrorist, -384f, -1552f, 52.03125f)]
	[DataRow(".spawn 10", CsTeam.Terrorist, -416f, -1608f, 64.814697f)]
	[DataRow(".spawn 11", CsTeam.Terrorist, -416f, -1696f, 66.03125f)]
	[DataRow(".spawn 1", CsTeam.CounterTerrorist, -360f, 2120f, 80.056595f)]
	[DataRow(".spawn 2", CsTeam.CounterTerrorist, -400f, 2192f, 82.439697f)]
	[DataRow(".spawn 3", CsTeam.CounterTerrorist, -476f, 2216f, 88.223145f)]
	[DataRow(".spawn 4", CsTeam.CounterTerrorist, -560f, 2192f, 82.439697f)]
	[DataRow(".spawn 5", CsTeam.CounterTerrorist, -608f, 2120f, 80.056595f)]
	// .tspawn / .ctspawn: the team's spawn, whatever team the player is in.
	[DataRow(".tspawn 1", CsTeam.CounterTerrorist, -128.004028f, -1632f, 55.867554f)]
	[DataRow(".tspawn 11", CsTeam.Spectator, -416f, -1696f, 66.03125f)]
	[DataRow(".ctspawn 1", CsTeam.Terrorist, -360f, 2120f, 80.056595f)]
	[DataRow(".ctspawn 5", CsTeam.Spectator, -608f, 2120f, 80.056595f)]
	[TestMethod]
	public void SpawnCommand_ShouldNotReturnNull_ShouldBeEqual(string spawn, CsTeam team, float x, float y, float z)
	{
		AssertPosition(x, y, z, SpawnFromChat(spawn, team));
	}

	[DataRow(".spawn 12", CsTeam.Terrorist)]
	[DataRow(".spawn 6", CsTeam.CounterTerrorist)]
	[DataRow(".spawn 1", CsTeam.Spectator)]
	[DataRow(".tspawn 12", CsTeam.CounterTerrorist)]
	[DataRow(".ctspawn 6", CsTeam.Terrorist)]
	[DataRow(".spawn abc", CsTeam.Terrorist)]
	[TestMethod]
	public void SpawnCommand_ShouldReturnNull(string spawn, CsTeam team)
	{
		Assert.IsNull(SpawnFromChat(spawn, team));
	}
}
