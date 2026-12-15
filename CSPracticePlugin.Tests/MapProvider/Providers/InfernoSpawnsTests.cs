using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Tests.MapProvider.Common;

namespace CSPracticePlugin.Tests.MapProvider.Providers;

[TestClass]
public class InfernoSpawnsTests : BaseSpawnsTest<InfernoSpawnsProvider>
{
	public override string MapName => MapNames.Inferno;

	// Expected positions are the ones in InfernoSpawnsProvider.
	[DataRow(".spawn 1", CsTeam.Terrorist, -1520.060059f, 430.890991f, 0.03125f)]
	[DataRow(".spawn 2", CsTeam.Terrorist, -1586.52002f, 440.790009f, 0.03125f)]
	[DataRow(".spawn 3", CsTeam.Terrorist, -1657.22998f, 419.576996f, 0.03125f)]
	[DataRow(".spawn 4", CsTeam.Terrorist, -1662.180054f, 288.761993f, 0.03125f)]
	[DataRow(".spawn 5", CsTeam.Terrorist, -1675.619995f, 351.695007f, 0.03125f)]
	[DataRow(".spawn 1", CsTeam.CounterTerrorist, 2292.060059f, 2027.689941f, 199.468185f)]
	[DataRow(".spawn 2", CsTeam.CounterTerrorist, 2353f, 1977f, 199.129715f)]
	[DataRow(".spawn 3", CsTeam.CounterTerrorist, 2397f, 2079f, 196.637909f)]
	[DataRow(".spawn 4", CsTeam.CounterTerrorist, 2456.830078f, 2153.159912f, 196.063141f)]
	[DataRow(".spawn 5", CsTeam.CounterTerrorist, 2472.349854f, 2005.969971f, 197.822189f)]
	[DataRow(".spawn 6", CsTeam.CounterTerrorist, 2493f, 2090f, 196.27269f)]
	// .tspawn / .ctspawn: the team's spawn, whatever team the player is in.
	[DataRow(".tspawn 1", CsTeam.CounterTerrorist, -1520.060059f, 430.890991f, 0.03125f)]
	[DataRow(".tspawn 5", CsTeam.Spectator, -1675.619995f, 351.695007f, 0.03125f)]
	[DataRow(".ctspawn 1", CsTeam.Terrorist, 2292.060059f, 2027.689941f, 199.468185f)]
	[DataRow(".ctspawn 6", CsTeam.Spectator, 2493f, 2090f, 196.27269f)]
	[TestMethod]
	public void SpawnCommand_ShouldNotReturnNull_ShouldBeEqual(string spawn, CsTeam team, float x, float y, float z)
	{
		AssertPosition(x, y, z, SpawnFromChat(spawn, team));
	}

	[DataRow(".spawn 6", CsTeam.Terrorist)]
	[DataRow(".spawn 7", CsTeam.CounterTerrorist)]
	[DataRow(".spawn 1", CsTeam.Spectator)]
	[DataRow(".tspawn 6", CsTeam.CounterTerrorist)]
	[DataRow(".ctspawn 7", CsTeam.Terrorist)]
	[DataRow(".spawn abc", CsTeam.Terrorist)]
	[TestMethod]
	public void SpawnCommand_ShouldReturnNull(string spawn, CsTeam team)
	{
		Assert.IsNull(SpawnFromChat(spawn, team));
	}
}
