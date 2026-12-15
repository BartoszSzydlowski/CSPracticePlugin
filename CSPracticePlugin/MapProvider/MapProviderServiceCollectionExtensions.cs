using CSPracticePlugin.MapProvider.Common;
using CSPracticePlugin.MapProvider.Providers;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.MapProvider;

public static class MapProviderServiceCollectionExtensions
{
	/// <summary>Registers the spawns provider of every supported map.</summary>
	public static IServiceCollection AddMapSpawnsProviders(this IServiceCollection services)
	{
		// Each new map needs only one line here.
		services.AddScoped<IBaseSpawnsProvider, AncientSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, AnubisSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, Dust2SpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, InfernoSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, MirageSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, NukeSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, OverpassSpawnsProvider>();
		return services;
	}
}
