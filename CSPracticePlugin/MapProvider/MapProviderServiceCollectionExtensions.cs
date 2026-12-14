using CSPracticePlugin.IoC;
using CSPracticePlugin.MapProvider.Common;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.MapProvider;

public static class MapProviderServiceCollectionExtensions
{
	/// <summary>Registers the spawns provider of every supported map.</summary>
	public static IServiceCollection AddMapSpawnsProviders(this IServiceCollection services)
	{
		// Every IBaseSpawnsProvider class is found by scanning: a new map needs no line here.
		services.AddScopedImplementationsOf<IBaseSpawnsProvider>();
		return services;
	}
}
