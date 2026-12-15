using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.State;

public static class StateServiceCollectionExtensions
{
	/// <summary>Registers the plugin's shared state.</summary>
	public static IServiceCollection AddPluginState(this IServiceCollection services)
	{
		services.AddScoped<IMapContext, MapContext>();
		return services;
	}
}
