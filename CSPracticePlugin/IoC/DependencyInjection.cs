using CounterStrikeSharp.API.Core;
using CSPracticePlugin.Commands;
using CSPracticePlugin.Events;
using CSPracticePlugin.Handlers;
using CSPracticePlugin.Listeners;
using CSPracticePlugin.MapProvider;
using CSPracticePlugin.Resolvers;
using CSPracticePlugin.State;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.IoC;

/// <summary>
/// Called by CounterStrikeSharp before it creates MainPlugin. Each module registers
/// its own services in the *ServiceCollectionExtensions class of its folder.
/// </summary>
public class DependencyInjection : IPluginServiceCollection<MainPlugin>
{
	public void ConfigureServices(IServiceCollection serviceCollection) => serviceCollection
		.AddPluginState()
		.AddMapSpawnsProviders()
		.AddResolvers()
		.AddHandlers()
		.AddChatCommands()
		.AddGameEventHandlers()
		.AddPluginListeners();
}
