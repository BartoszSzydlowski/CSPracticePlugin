using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Tests.MapProvider.Common;

namespace CSPracticePlugin.Tests.MapProvider.Providers;

[TestClass]
public class AncientSpawnsTests : BaseSpawnsTest<AncientSpawnsProvider>
{
	public override string MapName => MapNames.Ancient;

	// Expected positions are the ones in AncientSpawnsProvider.
	[DataRow(".spawn 1", CsTeam.Terrorist, -328f, -2288f, -99.255737f)]
	[DataRow(".spawn 2", CsTeam.Terrorist, -392f, -2224f, -99.255737f)]
	[DataRow(".spawn 3", CsTeam.Terrorist, -456f, -2288f, -99.255737f)]
	[DataRow(".spawn 4", CsTeam.Terrorist, -520f, -2224f, -99.255737f)]
	[DataRow(".spawn 5", CsTeam.Terrorist, -584f, -2288f, -98.776489f)]
	[DataRow(".spawn 1", CsTeam.CounterTerrorist, -192f, 1696f, 88.793152f)]
	[DataRow(".spawn 2", CsTeam.CounterTerrorist, -256f, 1728f, 88.993805f)]
	[DataRow(".spawn 3", CsTeam.CounterTerrorist, -352f, 1728f, 91.708435f)]
	[DataRow(".spawn 4", CsTeam.CounterTerrorist, -448f, 1728f, 93.399132f)]
	[DataRow(".spawn 5", CsTeam.CounterTerrorist, -512f, 1696f, 88.842323f)]
	// .tspawn / .ctspawn: the team's spawn, whatever team the player is in.
	[DataRow(".tspawn 1", CsTeam.CounterTerrorist, -328f, -2288f, -99.255737f)]
	[DataRow(".tspawn 5", CsTeam.Spectator, -584f, -2288f, -98.776489f)]
	[DataRow(".ctspawn 1", CsTeam.Terrorist, -192f, 1696f, 88.793152f)]
	[DataRow(".ctspawn 5", CsTeam.Spectator, -512f, 1696f, 88.842323f)]
	[TestMethod]
	public void SpawnCommand_ShouldNotReturnNull_ShouldBeEqual(string spawn, CsTeam team, float x, float y, float z)
	{
		AssertPosition(x, y, z, SpawnFromChat(spawn, team));
	}

	[DataRow(".spawn 6", CsTeam.Terrorist)]
	[DataRow(".spawn 6", CsTeam.CounterTerrorist)]
	[DataRow(".spawn 1", CsTeam.Spectator)]
	[DataRow(".tspawn 6", CsTeam.CounterTerrorist)]
	[DataRow(".ctspawn 6", CsTeam.Terrorist)]
	[DataRow(".spawn abc", CsTeam.Terrorist)]
	[TestMethod]
	public void SpawnCommand_ShouldReturnNull(string spawn, CsTeam team)
	{
		Assert.IsNull(SpawnFromChat(spawn, team));
	}
}
