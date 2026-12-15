using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Listeners;

public static class ListenersServiceCollectionExtensions
{
	/// <summary>Registers the classes whose [ListenerHandler&lt;T&gt;] methods MainPlugin registers on load.</summary>
	public static IServiceCollection AddPluginListeners(this IServiceCollection services)
	{
		// Each new class of listeners needs only one line here.
		services.AddScoped<IPluginListeners, MapStartListener>();
		return services;
	}
}
