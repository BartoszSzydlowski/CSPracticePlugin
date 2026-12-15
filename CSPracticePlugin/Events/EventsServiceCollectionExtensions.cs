using CSPracticePlugin.IoC;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Events;

public static class EventsServiceCollectionExtensions
{
	/// <summary>Registers the classes whose [GameEventHandler] methods MainPlugin registers on load.</summary>
	public static IServiceCollection AddGameEventHandlers(this IServiceCollection services)
	{
		// Every IGameEventHandlers class is found by scanning: a new one needs no line here.
		services.AddScopedImplementationsOf<IGameEventHandlers>();
		return services;
	}
}
