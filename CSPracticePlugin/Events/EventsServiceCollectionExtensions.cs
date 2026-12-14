using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Events;

public static class EventsServiceCollectionExtensions
{
	/// <summary>Registers the classes whose [GameEventHandler] methods MainPlugin registers on load.</summary>
	public static IServiceCollection AddGameEventHandlers(this IServiceCollection services)
	{
		// Each new class of game event handlers needs only one line here.
		services.AddScoped<IGameEventHandlers, PlayerChatEventHandler>();
		return services;
	}
}
