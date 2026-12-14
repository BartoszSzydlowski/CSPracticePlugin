using CounterStrikeSharp.API.Core;
using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.Commands.Spawn;
using CSPracticePlugin.Events;
using CSPracticePlugin.Handlers;
using CSPracticePlugin.Listeners;
using CSPracticePlugin.MapProvider.Common;
using CSPracticePlugin.MapProvider.Providers;
using CSPracticePlugin.Resolvers;
using CSPracticePlugin.State;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.IoC;

public class DependencyInjection : IPluginServiceCollection<MainPlugin>
{
	public void ConfigureServices(IServiceCollection serviceCollection)
	{
		RegisterState(serviceCollection);
		RegisterMapResolver(serviceCollection);
		RegisterMapSpawns(serviceCollection);
		RegisterHandlers(serviceCollection);
		RegisterChatCommands(serviceCollection);
		RegisterEventHandlers(serviceCollection);
		RegisterListeners(serviceCollection);
	}

	private static void RegisterState(IServiceCollection services)
	{
		services.AddScoped<IMapContext, MapContext>();
	}

	private static void RegisterMapResolver(IServiceCollection services)
	{
		services.AddScoped<IMapResolver, MapResolver>();
	}

	private static void RegisterMapSpawns(IServiceCollection services)
	{
		services.AddScoped<IBaseSpawnsProvider, AncientSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, AnubisSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, Dust2SpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, InfernoSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, MirageSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, NukeSpawnsProvider>();
		services.AddScoped<IBaseSpawnsProvider, OverpassSpawnsProvider>();
	}

	private static void RegisterHandlers(IServiceCollection services)
	{
		services.AddScoped<ISpawnCommandHandler, SpawnCommandHandler>();
		services.AddScoped<IMapSpawnsInitializer, MapSpawnsInitializer>();
	}

	private static void RegisterChatCommands(IServiceCollection services)
	{
		services.AddScoped<IChatCommandDispatcher, ChatCommandDispatcher>();

		// Each new chat command needs only one line here.
		services.AddScoped<IChatCommand, SpawnChatCommand>();
	}

	private static void RegisterEventHandlers(IServiceCollection services)
	{
		// Each new class of game event handlers needs only one line here.
		services.AddScoped<IGameEventHandlers, PlayerChatEventHandler>();
	}

	private static void RegisterListeners(IServiceCollection services)
	{
		// Each new class of listeners needs only one line here.
		services.AddScoped<IPluginListeners, MapStartListener>();
	}
}