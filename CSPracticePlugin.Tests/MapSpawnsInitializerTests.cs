using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.Handlers;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.State;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Tests;

/// <summary>What happens when a map starts (OnMapStart, or Load after a hot reload).</summary>
[TestClass]
public class MapSpawnsInitializerTests
{
	private ServiceProvider _services = default!;
	private IServiceScope _scope = default!;
	private IMapSpawnsInitializer _initializer = default!;
	private IMapContext _mapContext = default!;
	private ISpawnCommandHandler _spawnCommandHandler = default!;

	[TestInitialize]
	public void TestInit()
	{
		_services = TestServices.Build();
		_scope = _services.CreateScope();
		var services = _scope.ServiceProvider;
		_initializer = services.GetRequiredService<IMapSpawnsInitializer>();
		_mapContext = services.GetRequiredService<IMapContext>();
		_spawnCommandHandler = services.GetRequiredService<ISpawnCommandHandler>();
	}

	[TestCleanup]
	public void TestCleanup()
	{
		_scope.Dispose();
		_services.Dispose();
	}

	[TestMethod]
	public void BeforeAnyMap_NoMapAndNoSpawns()
	{
		Assert.AreEqual(string.Empty, _mapContext.MapName);
		Assert.AreEqual(0, _spawnCommandHandler.TSpawnCoordinates.Count);
		Assert.AreEqual(0, _spawnCommandHandler.CTSpawnCoordinates.Count);
		Assert.IsNull(_spawnCommandHandler.GetSpawn(CsTeam.Terrorist, 1));
	}

	[TestMethod]
	public void SupportedMap_StoresNameAndLoadsItsSpawns()
	{
		_initializer.Initialize(MapNames.Mirage);

		var mirage = new MirageSpawnsProvider();
		Assert.AreEqual(MapNames.Mirage, _mapContext.MapName);
		AssertSameSpawns(mirage.TSpawnCoordinates, _spawnCommandHandler.TSpawnCoordinates);
		AssertSameSpawns(mirage.CTSpawnCoordinates, _spawnCommandHandler.CTSpawnCoordinates);
	}

	[TestMethod]
	public void NextSupportedMap_ReplacesTheSpawns()
	{
		_initializer.Initialize(MapNames.Mirage);
		_initializer.Initialize(MapNames.Dust2);

		var dust2 = new Dust2SpawnsProvider();
		Assert.AreEqual(MapNames.Dust2, _mapContext.MapName);
		AssertSameSpawns(dust2.TSpawnCoordinates, _spawnCommandHandler.TSpawnCoordinates);
		AssertSameSpawns(dust2.CTSpawnCoordinates, _spawnCommandHandler.CTSpawnCoordinates);
	}

	// Current behaviour, not necessarily the wanted one: an unsupported map keeps the
	// previous map's spawns. Change this test if such a map should clear them instead.
	[TestMethod]
	public void UnsupportedMap_StoresNameButKeepsPreviousSpawns()
	{
		_initializer.Initialize(MapNames.Mirage);
		_initializer.Initialize(MapNames.Train);

		var mirage = new MirageSpawnsProvider();
		Assert.AreEqual(MapNames.Train, _mapContext.MapName);
		AssertSameSpawns(mirage.TSpawnCoordinates, _spawnCommandHandler.TSpawnCoordinates);
		AssertSameSpawns(mirage.CTSpawnCoordinates, _spawnCommandHandler.CTSpawnCoordinates);
	}

	[TestMethod]
	public void UnsupportedFirstMap_LeavesNoSpawns()
	{
		_initializer.Initialize(MapNames.Train);

		Assert.AreEqual(MapNames.Train, _mapContext.MapName);
		Assert.AreEqual(0, _spawnCommandHandler.TSpawnCoordinates.Count);
		Assert.AreEqual(0, _spawnCommandHandler.CTSpawnCoordinates.Count);
	}

	private static void AssertSameSpawns(Dictionary<int, Vector> expected, Dictionary<int, Vector> actual)
	{
		CollectionAssert.AreEquivalent(expected.Keys.ToList(), actual.Keys.ToList());
		foreach (var (number, position) in expected)
			Assert.AreEqual(position.ToString(), actual[number].ToString(), $"spawn {number}");
	}
}
