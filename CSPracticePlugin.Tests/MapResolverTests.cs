using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Consts;
using CSPracticePlugin.MapProvider.Common;
using CSPracticePlugin.Resolvers;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Tests;

[TestClass]
public class MapResolverTests
{
	private ServiceProvider _services = default!;
	private IServiceScope _scope = default!;
	private IMapResolver _resolver = default!;
	private List<IBaseSpawnsProvider> _providers = default!;

	[TestInitialize]
	public void TestInit()
	{
		_services = TestServices.Build();
		_scope = _services.CreateScope();
		_resolver = _scope.ServiceProvider.GetRequiredService<IMapResolver>();
		_providers = _scope.ServiceProvider.GetServices<IBaseSpawnsProvider>().ToList();
	}

	[TestCleanup]
	public void TestCleanup()
	{
		_scope.Dispose();
		_services.Dispose();
	}

	[TestMethod]
	public void EveryProvider_IsResolvedByItsMapName()
	{
		Assert.IsTrue(_providers.Count > 0);
		foreach (var provider in _providers)
			Assert.AreSame(provider, _resolver.Resolve(provider.MapName), provider.MapName);
	}

	[TestMethod]
	public void ProviderMapNames_AreUniqueAndKnown()
	{
		var knownMapNames = typeof(MapNames).GetFields()
			.Where(f => f.IsLiteral)
			.Select(f => (string)f.GetRawConstantValue()!)
			.ToHashSet();
		var mapNames = _providers.Select(p => p.MapName).ToList();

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
		Assert.IsNull(_resolver.Resolve(mapName));
	}

	[TestMethod]
	public void GetSpawn_ReturnsTheNumberedSpawnOrNull()
	{
		var first = new Vector(1f, 2f, 3f);
		var spawns = new Dictionary<int, Vector> { { 1, first }, { 2, new Vector(4f, 5f, 6f) } };

		Assert.AreSame(first, _resolver.GetSpawn(1, spawns));
		Assert.IsNull(_resolver.GetSpawn(0, spawns));
		Assert.IsNull(_resolver.GetSpawn(3, spawns));
		Assert.IsNull(_resolver.GetSpawn(1, []));
	}
}
