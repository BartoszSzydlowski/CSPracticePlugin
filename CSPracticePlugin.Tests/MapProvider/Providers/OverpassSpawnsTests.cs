using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Tests.MapProvider.Common;

namespace CSPracticePlugin.Tests.MapProvider.Providers;

[TestClass]
public class OverpassSpawnsTests : BaseSpawnsTest<OverpassSpawnsProvider>
{
	public override string MapName => MapNames.Overpass;

	// Expected positions are the ones in OverpassSpawnsProvider.
	[DataRow(".spawn 1", CsTeam.Terrorist, -1510.397949f, -3053.881836f, 344.031189f)]
	[DataRow(".spawn 2", CsTeam.Terrorist, -1499f, -3126f, 337.395813f)]
	[DataRow(".spawn 3", CsTeam.Terrorist, -1463f, -3190f, 340.642853f)]
	[DataRow(".spawn 4", CsTeam.Terrorist, -1448f, -3076f, 325.655426f)]
	[DataRow(".spawn 5", CsTeam.Terrorist, -1422.387085f, -3129.729248f, 328.918091f)]
	[DataRow(".spawn 6", CsTeam.Terrorist, -1395f, -3190f, 332.733887f)]
	[DataRow(".spawn 7", CsTeam.Terrorist, -1391f, -3262f, 340.631561f)]
	[DataRow(".spawn 8", CsTeam.Terrorist, -1363f, -3122f, 321.113556f)]
	[DataRow(".spawn 9", CsTeam.Terrorist, -1331f, -3190f, 325.290894f)]
	[DataRow(".spawn 10", CsTeam.Terrorist, -1327f, -3262f, 333.188385f)]
	[DataRow(".spawn 11", CsTeam.Terrorist, -1271f, -3262f, 326.676392f)]
	[DataRow(".spawn 1", CsTeam.CounterTerrorist, -2190f, 817f, 540.03125f)]
	[DataRow(".spawn 2", CsTeam.CounterTerrorist, -2199f, 740f, 540.03125f)]
	[DataRow(".spawn 3", CsTeam.CounterTerrorist, -2275f, 842f, 540.03125f)]
	[DataRow(".spawn 4", CsTeam.CounterTerrorist, -2273f, 770f, 540.03125f)]
	[DataRow(".spawn 5", CsTeam.CounterTerrorist, -2343f, 797f, 540.03125f)]
	// .tspawn / .ctspawn: the team's spawn, whatever team the player is in.
	[DataRow(".tspawn 1", CsTeam.CounterTerrorist, -1510.397949f, -3053.881836f, 344.031189f)]
	[DataRow(".tspawn 11", CsTeam.Spectator, -1271f, -3262f, 326.676392f)]
	[DataRow(".ctspawn 1", CsTeam.Terrorist, -2190f, 817f, 540.03125f)]
	[DataRow(".ctspawn 5", CsTeam.Spectator, -2343f, 797f, 540.03125f)]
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
