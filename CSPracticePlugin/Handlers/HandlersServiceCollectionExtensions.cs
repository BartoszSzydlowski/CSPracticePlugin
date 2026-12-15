using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Handlers;

public static class HandlersServiceCollectionExtensions
{
	/// <summary>Registers the services that load a map's spawns and teleport players to them.</summary>
	public static IServiceCollection AddHandlers(this IServiceCollection services)
	{
		services.AddScoped<ISpawnCommandHandler, SpawnCommandHandler>();
		services.AddScoped<IMapSpawnsInitializer, MapSpawnsInitializer>();
		return services;
	}
}
