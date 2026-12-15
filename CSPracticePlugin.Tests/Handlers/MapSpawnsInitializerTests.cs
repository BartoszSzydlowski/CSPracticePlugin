using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.Handlers;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.State;
using CSPracticePlugin.Tests.Common;

namespace CSPracticePlugin.Tests.Handlers;

/// <summary>What happens when a map starts (OnMapStart, or Load after a hot reload).</summary>
[TestClass]
public class MapSpawnsInitializerTests : ContainerTestBase
{
	private IMapSpawnsInitializer Initializer => GetService<IMapSpawnsInitializer>();
	private IMapContext MapContext => GetService<IMapContext>();
	private ISpawnCommandHandler SpawnCommandHandler => GetService<ISpawnCommandHandler>();

	[TestMethod]
	public void BeforeAnyMap_NoMapAndNoSpawns()
	{
		Assert.AreEqual(string.Empty, MapContext.MapName);
		Assert.AreEqual(0, SpawnCommandHandler.TSpawnCoordinates.Count);
		Assert.AreEqual(0, SpawnCommandHandler.CTSpawnCoordinates.Count);
		Assert.IsNull(SpawnCommandHandler.GetSpawn(CsTeam.Terrorist, 1));
	}

	[TestMethod]
	public void SupportedMap_StoresNameAndLoadsItsSpawns()
	{
		Initializer.Initialize(MapNames.Mirage);

		var mirage = new MirageSpawnsProvider();
		Assert.AreEqual(MapNames.Mirage, MapContext.MapName);
		AssertSameSpawns(mirage.TSpawnCoordinates, SpawnCommandHandler.TSpawnCoordinates);
		AssertSameSpawns(mirage.CTSpawnCoordinates, SpawnCommandHandler.CTSpawnCoordinates);
	}

	[TestMethod]
	public void NextSupportedMap_ReplacesTheSpawns()
	{
		Initializer.Initialize(MapNames.Mirage);
		Initializer.Initialize(MapNames.Dust2);

		var dust2 = new Dust2SpawnsProvider();
		Assert.AreEqual(MapNames.Dust2, MapContext.MapName);
		AssertSameSpawns(dust2.TSpawnCoordinates, SpawnCommandHandler.TSpawnCoordinates);
		AssertSameSpawns(dust2.CTSpawnCoordinates, SpawnCommandHandler.CTSpawnCoordinates);
	}

	// Current behaviour, not necessarily the wanted one: an unsupported map keeps the
	// previous map's spawns. Change this test if such a map should clear them instead.
	[TestMethod]
	public void UnsupportedMap_StoresNameButKeepsPreviousSpawns()
	{
		Initializer.Initialize(MapNames.Mirage);
		Initializer.Initialize(MapNames.Train);

		var mirage = new MirageSpawnsProvider();
		Assert.AreEqual(MapNames.Train, MapContext.MapName);
		AssertSameSpawns(mirage.TSpawnCoordinates, SpawnCommandHandler.TSpawnCoordinates);
		AssertSameSpawns(mirage.CTSpawnCoordinates, SpawnCommandHandler.CTSpawnCoordinates);
	}

	[TestMethod]
	public void UnsupportedFirstMap_LeavesNoSpawns()
	{
		Initializer.Initialize(MapNames.Train);

		Assert.AreEqual(MapNames.Train, MapContext.MapName);
		Assert.AreEqual(0, SpawnCommandHandler.TSpawnCoordinates.Count);
		Assert.AreEqual(0, SpawnCommandHandler.CTSpawnCoordinates.Count);
	}

	private static void AssertSameSpawns(Dictionary<int, Vector> expected, Dictionary<int, Vector> actual)
	{
		CollectionAssert.AreEquivalent(expected.Keys.ToList(), actual.Keys.ToList());
		foreach (var (number, position) in expected)
			Assert.AreEqual(position.ToString(), actual[number].ToString(), $"spawn {number}");
	}
}
