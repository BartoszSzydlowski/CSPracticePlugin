using CSPracticePlugin.Resolvers;
using CSPracticePlugin.State;
using Microsoft.Extensions.Logging;

namespace CSPracticePlugin.Handlers;

public class MapSpawnsInitializer(
	IMapContext mapContext,
	IMapResolver mapResolver,
	ISpawnCommandHandler spawnCommandHandler,
	ILogger<MapSpawnsInitializer> logger) : IMapSpawnsInitializer
{
	public void Initialize(string mapName)
	{
		mapContext.MapName = mapName;

		var mapSpawns = mapResolver.Resolve(mapName);
		if (mapSpawns != null)
		{
			spawnCommandHandler.TSpawnCoordinates = mapSpawns.TSpawnCoordinates;
			spawnCommandHandler.CTSpawnCoordinates = mapSpawns.CTSpawnCoordinates;
		}

		logger.LogInformation("Started map {mapName}", string.IsNullOrWhiteSpace(mapName) ? "map name not init" : mapName);
	}
}
