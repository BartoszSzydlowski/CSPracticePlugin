using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Tests.MapProvider.Common;

namespace CSPracticePlugin.Tests.MapProvider.Providers;

[TestClass]
public class MirageSpawnsTests : BaseSpawnsTest<MirageSpawnsProvider>
{
	public override string MapName => MapNames.Mirage;

	// Expected positions are the ones in MirageSpawnsProvider.
	[DataRow(".spawn 1", CsTeam.Terrorist, 1136f, -256f, -144f)]
	[DataRow(".spawn 2", CsTeam.Terrorist, 1136f, -160f, -144f)]
	[DataRow(".spawn 3", CsTeam.Terrorist, 1136f, -64f, -144f)]
	[DataRow(".spawn 4", CsTeam.Terrorist, 1136f, 32f, -144f)]
	[DataRow(".spawn 5", CsTeam.Terrorist, 1216f, -307f, -144f)]
	[DataRow(".spawn 6", CsTeam.Terrorist, 1216f, -211f, -144f)]
	[DataRow(".spawn 7", CsTeam.Terrorist, 1216f, -115f, -144f)]
	[DataRow(".spawn 8", CsTeam.Terrorist, 1216f, -16f, -144f)]
	[DataRow(".spawn 9", CsTeam.Terrorist, 1296f, -352f, -144f)]
	[DataRow(".spawn 10", CsTeam.Terrorist, 1296f, 32f, -144f)]
	[DataRow(".spawn 1", CsTeam.CounterTerrorist, -1776f, -1976f, -240f)]
	[DataRow(".spawn 2", CsTeam.CounterTerrorist, -1776f, -1800f, -240f)]
	[DataRow(".spawn 3", CsTeam.CounterTerrorist, -1720f, -1896f, -240f)]
	[DataRow(".spawn 4", CsTeam.CounterTerrorist, -1656f, -1800f, -240f)]
	[DataRow(".spawn 5", CsTeam.CounterTerrorist, -1656f, -1976f, -240f)]
	// .tspawn / .ctspawn: the team's spawn, whatever team the player is in.
	[DataRow(".tspawn 1", CsTeam.CounterTerrorist, 1136f, -256f, -144f)]
	[DataRow(".tspawn 10", CsTeam.Spectator, 1296f, 32f, -144f)]
	[DataRow(".tspawn 5", CsTeam.Terrorist, 1216f, -307f, -144f)]
	[DataRow(".ctspawn 3", CsTeam.Terrorist, -1720f, -1896f, -240f)]
	[DataRow(".ctspawn 5", CsTeam.Spectator, -1656f, -1976f, -240f)]
	[DataRow(".ctspawn 1", CsTeam.CounterTerrorist, -1776f, -1976f, -240f)]
	[TestMethod]
	public void SpawnCommand_ShouldNotReturnNull_ShouldBeEqual(string spawn, CsTeam team, float x, float y, float z)
	{
		AssertPosition(x, y, z, SpawnFromChat(spawn, team));
	}

	[DataRow(".spawn 22", CsTeam.Terrorist)]
	[DataRow(".spawn ddddddd", CsTeam.Terrorist)]
	[DataRow(".spawn 22 123", CsTeam.Terrorist)]
	[DataRow(".spawn 6", CsTeam.CounterTerrorist)]
	[DataRow(".spawn 1", CsTeam.Spectator)]
	[DataRow(".ctspawn 6", CsTeam.Terrorist)]
	[DataRow(".tspawn 11", CsTeam.CounterTerrorist)]
	[TestMethod]
	public void SpawnCommand_ShouldReturnNull(string spawn, CsTeam team)
	{
		Assert.IsNull(SpawnFromChat(spawn, team));
	}
}
