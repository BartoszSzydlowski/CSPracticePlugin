using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Commands.Spawn;
using CSPracticePlugin.Handlers;
using CSPracticePlugin.State;

namespace CSPracticePlugin.Tests.Handlers;

/// <summary>
/// The parts of the spawn commands that need no player. TeleportToSpawn itself calls the
/// server's native API (player, pawn, chat) and can only be checked in game.
/// </summary>
[TestClass]
public class SpawnCommandHandlerTests
{
	private static readonly Vector T1 = new(1f, 1f, 1f);
	private static readonly Vector T2 = new(2f, 2f, 2f);
	private static readonly Vector Ct1 = new(-1f, -1f, -1f);

	private readonly SpawnCommandHandler _handler = new(new MapContext())
	{
		TSpawnCoordinates = new() { { 1, T1 }, { 2, T2 } },
		CTSpawnCoordinates = new() { { 1, Ct1 } },
	};

	[TestMethod]
	public void GetSpawn_PicksTheTeamsSpawns()
	{
		Assert.AreSame(T1, _handler.GetSpawn(CsTeam.Terrorist, 1));
		Assert.AreSame(T2, _handler.GetSpawn(CsTeam.Terrorist, 2));
		Assert.AreSame(Ct1, _handler.GetSpawn(CsTeam.CounterTerrorist, 1));
	}

	[DataRow(CsTeam.Terrorist, 0)]
	[DataRow(CsTeam.Terrorist, 3)]
	[DataRow(CsTeam.CounterTerrorist, 2)]
	[DataRow(CsTeam.Terrorist, -1)]
	[TestMethod]
	public void GetSpawn_NumberNotOnMap_ReturnsNull(CsTeam team, int number)
	{
		Assert.IsNull(_handler.GetSpawn(team, number));
	}

	[DataRow(CsTeam.Spectator)]
	[DataRow(CsTeam.None)]
	[TestMethod]
	public void GetSpawn_TeamWithoutSpawns_ReturnsNull(CsTeam team)
	{
		Assert.IsNull(_handler.GetSpawn(team, 1));
	}

	[TestMethod]
	public void GetSpawn_NoSpawnsLoaded_ReturnsNull()
	{
		var empty = new SpawnCommandHandler(new MapContext());

		Assert.IsNull(empty.GetSpawn(CsTeam.Terrorist, 1));
		Assert.IsNull(empty.GetSpawn(CsTeam.CounterTerrorist, 1));
	}

	[DataRow("1", 1)]
	[DataRow("10", 10)]
	[DataRow("007", 7)]
	[DataRow("000", 0)]
	[DataRow("999", 999)]
	[TestMethod]
	public void ParseSpawnNumber_ReadsTheMatchedNumber(string argument, int expected)
	{
		var match = new SpawnChatCommand(_handler).ArgumentsPattern.Match(argument);

		Assert.IsTrue(match.Success);
		Assert.AreEqual(expected, SpawnChatCommandBase.ParseSpawnNumber(match));
	}
}
