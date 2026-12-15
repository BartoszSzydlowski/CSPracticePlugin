using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Tests.MapProvider.Common;

namespace CSPracticePlugin.Tests.MapProvider.Providers;

[TestClass]
public class Dust2SpawnsTests : BaseSpawnsTest<Dust2SpawnsProvider>
{
	public override string MapName => MapNames.Dust2;

	// Expected positions are the ones in Dust2SpawnsProvider.
	[DataRow(".spawn 1", CsTeam.Terrorist, -332f, -754f, 138.16922f)]
	[DataRow(".spawn 2", CsTeam.Terrorist, -367f, -808f, 144.104218f)]
	[DataRow(".spawn 3", CsTeam.Terrorist, -428f, -843f, 156.405899f)]
	[DataRow(".spawn 4", CsTeam.Terrorist, -493f, -808f, 169.493423f)]
	[DataRow(".spawn 5", CsTeam.Terrorist, -533f, -754f, 175.41806f)]
	[DataRow(".spawn 6", CsTeam.Terrorist, -657.271362f, -755.879639f, 182.337753f)]
	[DataRow(".spawn 7", CsTeam.Terrorist, -696.844604f, -806.623718f, 180.301468f)]
	[DataRow(".spawn 8", CsTeam.Terrorist, -760.662964f, -836.174011f, 180.705933f)]
	[DataRow(".spawn 9", CsTeam.Terrorist, -822.365173f, -795.64209f, 180.864716f)]
	[DataRow(".spawn 10", CsTeam.Terrorist, -857.506531f, -738.361328f, 183.436768f)]
	[DataRow(".spawn 11", CsTeam.Terrorist, -980f, -754f, 183.110443f)]
	[DataRow(".spawn 12", CsTeam.Terrorist, -1015f, -808f, 179.732513f)]
	[DataRow(".spawn 13", CsTeam.Terrorist, -1076f, -843f, 180.466232f)]
	[DataRow(".spawn 14", CsTeam.Terrorist, -1141f, -808f, 180.029617f)]
	[DataRow(".spawn 15", CsTeam.Terrorist, -1181f, -754f, 183.110443f)]
	[DataRow(".spawn 1", CsTeam.CounterTerrorist, 160.122742f, 2369.67627f, -56.599121f)]
	[DataRow(".spawn 2", CsTeam.CounterTerrorist, 182.249908f, 2439.011719f, -57.388428f)]
	[DataRow(".spawn 3", CsTeam.CounterTerrorist, 258.159393f, 2480.553711f, -58.393921f)]
	[DataRow(".spawn 4", CsTeam.CounterTerrorist, 334.368744f, 2433.733643f, -56.988647f)]
	[DataRow(".spawn 5", CsTeam.CounterTerrorist, 351.39212f, 2352.942383f, -57.179382f)]
	// .tspawn / .ctspawn: the team's spawn, whatever team the player is in.
	[DataRow(".tspawn 1", CsTeam.CounterTerrorist, -332f, -754f, 138.16922f)]
	[DataRow(".tspawn 15", CsTeam.Spectator, -1181f, -754f, 183.110443f)]
	[DataRow(".ctspawn 1", CsTeam.Terrorist, 160.122742f, 2369.67627f, -56.599121f)]
	[DataRow(".ctspawn 5", CsTeam.Spectator, 351.39212f, 2352.942383f, -57.179382f)]
	[TestMethod]
	public void SpawnCommand_ShouldNotReturnNull_ShouldBeEqual(string spawn, CsTeam team, float x, float y, float z)
	{
		AssertPosition(x, y, z, SpawnFromChat(spawn, team));
	}

	[DataRow(".spawn 16", CsTeam.Terrorist)]
	[DataRow(".spawn 6", CsTeam.CounterTerrorist)]
	[DataRow(".spawn 1", CsTeam.Spectator)]
	[DataRow(".tspawn 16", CsTeam.CounterTerrorist)]
	[DataRow(".ctspawn 6", CsTeam.Terrorist)]
	[DataRow(".spawn abc", CsTeam.Terrorist)]
	[TestMethod]
	public void SpawnCommand_ShouldReturnNull(string spawn, CsTeam team)
	{
		Assert.IsNull(SpawnFromChat(spawn, team));
	}
}
