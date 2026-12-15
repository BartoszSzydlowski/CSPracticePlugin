using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.Commands.Spawn;
using CSPracticePlugin.Handlers;
using CSPracticePlugin.MapProvider.Common;
using CSPracticePlugin.Resolvers;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Tests;

/// <summary>
/// Base for the spawn tests of one map. It builds the plugin's real container,
/// starts the map the way OnMapStart does on the server, and sends chat text
/// through the real dispatcher and spawn command. Only the teleport itself is
/// left out, because it needs a player on a running server.
///
/// A map's test class inherits the checks below, which every map should pass,
/// and adds its own [DataRow] cases with <see cref="SpawnFromChat"/>.
/// </summary>
public abstract class BaseSpawnsTest<TProvider> where TProvider : IBaseSpawnsProvider
{
	private const float PositionTolerance = 0.01f;

	public abstract string MapName { get; }

	/// <summary>The map's spawns as the plugin defines them.</summary>
	protected TProvider Provider { get; private set; } = default!;

	private ServiceProvider _services = default!;
	private IServiceScope _scope = default!;
	private IChatCommandDispatcher _dispatcher = default!;
	private ISpawnCommandHandler _spawnCommandHandler = default!;
	private IMapResolver _mapResolver = default!;

	[TestInitialize]
	public void TestInit()
	{
		_services = TestServices.Build();
		_scope = _services.CreateScope();
		var services = _scope.ServiceProvider;

		// The same call the plugin makes when the map starts.
		services.GetRequiredService<IMapSpawnsInitializer>().Initialize(MapName);

		_dispatcher = services.GetRequiredService<IChatCommandDispatcher>();
		_spawnCommandHandler = services.GetRequiredService<ISpawnCommandHandler>();
		_mapResolver = services.GetRequiredService<IMapResolver>();
		Provider = services.GetServices<IBaseSpawnsProvider>().OfType<TProvider>().Single();
	}

	[TestCleanup]
	public void TestCleanup()
	{
		_scope.Dispose();
		_services.Dispose();
	}

	/// <summary>
	/// Where a player in <paramref name="playerTeam"/> would be teleported after typing
	/// <paramref name="chatText"/> (.spawn, .tspawn or .ctspawn), or null when the plugin
	/// would not teleport them.
	/// </summary>
	protected Vector? SpawnFromChat(string chatText, CsTeam playerTeam)
	{
		var resolved = _dispatcher.Resolve(chatText);
		if (resolved is not { ArgumentsValid: true, Command: SpawnChatCommandBase command })
			return null;

		return _spawnCommandHandler.GetSpawn(
			command.GetSpawnTeam(playerTeam),
			SpawnChatCommandBase.ParseSpawnNumber(resolved.Arguments));
	}

	protected static void AssertPosition(float x, float y, float z, Vector? actual)
	{
		Assert.IsNotNull(actual, "Expected a spawn position, got none.");
		Assert.AreEqual(x, actual.X, PositionTolerance, $"X of {actual}");
		Assert.AreEqual(y, actual.Y, PositionTolerance, $"Y of {actual}");
		Assert.AreEqual(z, actual.Z, PositionTolerance, $"Z of {actual}");
	}

	// Checks every map gets from this class.

	[TestMethod]
	public void Map_ResolvesToItsProvider()
	{
		Assert.AreEqual(MapName, Provider.MapName);
		Assert.IsInstanceOfType<TProvider>(_mapResolver.Resolve(MapName));
	}

	[DataRow(CsTeam.Terrorist)]
	[DataRow(CsTeam.CounterTerrorist)]
	[TestMethod]
	public void EverySpawn_ChatCommandReturnsProviderPosition(CsTeam team)
	{
		var spawns = ProviderSpawns(team);
		Assert.IsTrue(spawns.Count > 0, $"{MapName} has no {team} spawns.");

		foreach (var (number, expected) in spawns)
			AssertPosition(expected.X, expected.Y, expected.Z, SpawnFromChat($".spawn {number}", team));
	}

	[DataRow(CsTeam.Terrorist)]
	[DataRow(CsTeam.CounterTerrorist)]
	[TestMethod]
	public void SpawnNumbers_AreConsecutiveFromOne(CsTeam team)
	{
		// The invalid-number message shows the lowest and highest number as a range.
		var numbers = ProviderSpawns(team).Keys.Order().ToList();
		CollectionAssert.AreEqual(Enumerable.Range(1, numbers.Count).ToList(), numbers);
	}

	[DataRow(CsTeam.Terrorist)]
	[DataRow(CsTeam.CounterTerrorist)]
	[TestMethod]
	public void SpawnPositions_AreDistinct(CsTeam team)
	{
		// Two numbers with the same position usually mean a copy-paste slip in the provider.
		var positions = ProviderSpawns(team).Values.Select(v => (v.X, v.Y, v.Z)).ToList();
		CollectionAssert.AllItemsAreUnique(positions);
	}

	[DataRow(CsTeam.Terrorist)]
	[DataRow(CsTeam.CounterTerrorist)]
	[TestMethod]
	public void SpawnOutsideRange_ReturnsNull(CsTeam team)
	{
		var last = ProviderSpawns(team).Keys.Max();

		Assert.IsNull(SpawnFromChat(".spawn 0", team));
		Assert.IsNull(SpawnFromChat($".spawn {last + 1}", team));
	}

	[DataRow(CsTeam.Spectator)]
	[DataRow(CsTeam.None)]
	[TestMethod]
	public void PlayerWithoutTeam_ReturnsNull(CsTeam team)
	{
		Assert.IsNull(SpawnFromChat(".spawn 1", team));
	}

	// .tspawn and .ctspawn use their team's spawns whatever team the player is in.
	[DataRow(".tspawn", CsTeam.Terrorist)]
	[DataRow(".ctspawn", CsTeam.CounterTerrorist)]
	[TestMethod]
	public void TeamSpawnCommand_ReturnsItsTeamsSpawnForEveryPlayerTeam(string command, CsTeam spawnTeam)
	{
		CsTeam[] playerTeams = [CsTeam.Terrorist, CsTeam.CounterTerrorist, CsTeam.Spectator, CsTeam.None];

		foreach (var playerTeam in playerTeams)
		{
			foreach (var (number, expected) in ProviderSpawns(spawnTeam))
				AssertPosition(expected.X, expected.Y, expected.Z, SpawnFromChat($"{command} {number}", playerTeam));
		}
	}

	[DataRow(".tspawn", CsTeam.Terrorist)]
	[DataRow(".ctspawn", CsTeam.CounterTerrorist)]
	[TestMethod]
	public void TeamSpawnCommandOutsideRange_ReturnsNull(string command, CsTeam spawnTeam)
	{
		var last = ProviderSpawns(spawnTeam).Keys.Max();

		Assert.IsNull(SpawnFromChat($"{command} 0", CsTeam.Spectator));
		Assert.IsNull(SpawnFromChat($"{command} {last + 1}", CsTeam.Spectator));
	}

	[DataRow(".spawn")]
	[DataRow(".spawn abc")]
	[DataRow(".spawn 1 2")]
	[DataRow(".spawn -1")]
	[DataRow("spawn 1")]
	[DataRow(".spawn1")]
	[DataRow(".tspawn")]
	[DataRow(".ctspawn abc")]
	[DataRow(".tspawn1")]
	[DataRow(".t spawn 1")]
	[TestMethod]
	public void MalformedCommand_ReturnsNull(string chatText)
	{
		Assert.IsNull(SpawnFromChat(chatText, CsTeam.Terrorist));
	}

	private Dictionary<int, Vector> ProviderSpawns(CsTeam team) => team switch
	{
		CsTeam.Terrorist => Provider.TSpawnCoordinates,
		CsTeam.CounterTerrorist => Provider.CTSpawnCoordinates,
		_ => throw new ArgumentOutOfRangeException(nameof(team), team, null),
	};
}
