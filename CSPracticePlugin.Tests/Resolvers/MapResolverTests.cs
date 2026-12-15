using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Common;
using CSPracticePlugin.Resolvers;
using CSPracticePlugin.Tests.Common;

namespace CSPracticePlugin.Tests.Resolvers;

[TestClass]
public class MapResolverTests : ContainerTestBase
{
	private IMapResolver Resolver => GetService<IMapResolver>();
	private List<IBaseSpawnsProvider> Providers => GetServices<IBaseSpawnsProvider>().ToList();

	[TestMethod]
	public void EveryProvider_IsResolvedByItsMapName()
	{
		var providers = Providers;
		Assert.IsTrue(providers.Count > 0);
		foreach (var provider in providers)
			Assert.AreSame(provider, Resolver.Resolve(provider.MapName), provider.MapName);
	}

	[TestMethod]
	public void ProviderMapNames_AreUniqueAndKnown()
	{
		var knownMapNames = typeof(MapNames).GetFields()
			.Where(f => f.IsLiteral)
			.Select(f => (string)f.GetRawConstantValue()!)
			.ToHashSet();
		var mapNames = Providers.Select(p => p.MapName).ToList();

		CollectionAssert.AllItemsAreUnique(mapNames);
		foreach (var mapName in mapNames)
			Assert.Contains(mapName, knownMapNames, $"{mapName} is not a constant in MapNames.");
	}

	// Map names come from the server in lower case; lookups are exact.
	[DataRow("de_unknown")]
	[DataRow("")]
	[DataRow("mirage")]
	[DataRow("DE_MIRAGE")]
	[DataRow(" de_mirage")]
	[DataRow(MapNames.Train)] // in MapNames, but no spawns provider yet
	[TestMethod]
	public void Resolve_MapWithoutProvider_ReturnsNull(string mapName)
	{
		Assert.IsNull(Resolver.Resolve(mapName));
	}

	[TestMethod]
	public void GetSpawn_ReturnsTheNumberedSpawnOrNull()
	{
		var first = new Vector(1f, 2f, 3f);
		var spawns = new Dictionary<int, Vector> { { 1, first }, { 2, new Vector(4f, 5f, 6f) } };

		Assert.AreSame(first, Resolver.GetSpawn(1, spawns));
		Assert.IsNull(Resolver.GetSpawn(0, spawns));
		Assert.IsNull(Resolver.GetSpawn(3, spawns));
		Assert.IsNull(Resolver.GetSpawn(1, []));
	}
}
