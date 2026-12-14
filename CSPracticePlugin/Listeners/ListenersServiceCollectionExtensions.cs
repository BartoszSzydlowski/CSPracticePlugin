using CSPracticePlugin.IoC;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Listeners;

public static class ListenersServiceCollectionExtensions
{
	/// <summary>Registers the classes whose [ListenerHandler&lt;T&gt;] methods MainPlugin registers on load.</summary>
	public static IServiceCollection AddPluginListeners(this IServiceCollection services)
	{
		// Every IPluginListeners class is found by scanning: a new one needs no line here.
		services.AddScopedImplementationsOf<IPluginListeners>();
		return services;
	}
}
