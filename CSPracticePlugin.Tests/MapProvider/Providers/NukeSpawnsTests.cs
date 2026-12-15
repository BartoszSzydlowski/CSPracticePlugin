using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Tests.MapProvider.Common;

namespace CSPracticePlugin.Tests.MapProvider.Providers;

[TestClass]
public class NukeSpawnsTests : BaseSpawnsTest<NukeSpawnsProvider>
{
	public override string MapName => MapNames.Nuke;

	// Expected positions are the ones in NukeSpawnsProvider.
	[DataRow(".spawn 1", CsTeam.Terrorist, -1808f, -1025f, -351.96875f)]
	[DataRow(".spawn 2", CsTeam.Terrorist, -1808f, -1089f, -351.96875f)]
	[DataRow(".spawn 3", CsTeam.Terrorist, -1832f, -1160f, -351.96875f)]
	[DataRow(".spawn 4", CsTeam.Terrorist, -1874f, -1076f, -351.96875f)]
	[DataRow(".spawn 5", CsTeam.Terrorist, -1878f, -980f, -351.96875f)]
	[DataRow(".spawn 6", CsTeam.Terrorist, -1929f, -1025f, -351.96875f)]
	[DataRow(".spawn 7", CsTeam.Terrorist, -1947.01001f, -965.109985f, -351.96875f)]
	[DataRow(".spawn 8", CsTeam.Terrorist, -1947.01001f, -1102.109985f, -351.96875f)]
	[DataRow(".spawn 1", CsTeam.CounterTerrorist, 2504f, -344f, -287.96875f)]
	[DataRow(".spawn 2", CsTeam.CounterTerrorist, 2512f, -504f, -284.439514f)]
	[DataRow(".spawn 3", CsTeam.CounterTerrorist, 2552f, -424f, -287.96875f)]
	[DataRow(".spawn 4", CsTeam.CounterTerrorist, 2584f, -504f, -287.96875f)]
	[DataRow(".spawn 5", CsTeam.CounterTerrorist, 2585f, -344f, -287.96875f)]
	// .tspawn / .ctspawn: the team's spawn, whatever team the player is in.
	[DataRow(".tspawn 1", CsTeam.CounterTerrorist, -1808f, -1025f, -351.96875f)]
	[DataRow(".tspawn 8", CsTeam.Spectator, -1947.01001f, -1102.109985f, -351.96875f)]
	[DataRow(".ctspawn 1", CsTeam.Terrorist, 2504f, -344f, -287.96875f)]
	[DataRow(".ctspawn 5", CsTeam.Spectator, 2585f, -344f, -287.96875f)]
	[TestMethod]
	public void SpawnCommand_ShouldNotReturnNull_ShouldBeEqual(string spawn, CsTeam team, float x, float y, float z)
	{
		AssertPosition(x, y, z, SpawnFromChat(spawn, team));
	}

	[DataRow(".spawn 9", CsTeam.Terrorist)]
	[DataRow(".spawn 6", CsTeam.CounterTerrorist)]
	[DataRow(".spawn 1", CsTeam.Spectator)]
	[DataRow(".tspawn 9", CsTeam.CounterTerrorist)]
	[DataRow(".ctspawn 6", CsTeam.Terrorist)]
	[DataRow(".spawn abc", CsTeam.Terrorist)]
	[TestMethod]
	public void SpawnCommand_ShouldReturnNull(string spawn, CsTeam team)
	{
		Assert.IsNull(SpawnFromChat(spawn, team));
	}
}
