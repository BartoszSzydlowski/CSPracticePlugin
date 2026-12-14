using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CSPracticePlugin.Events;
using CSPracticePlugin.Handlers;
using CSPracticePlugin.Listeners;

namespace CSPracticePlugin;

public class MainPlugin(
	IEnumerable<IGameEventHandlers> eventHandlers,
	IEnumerable<IPluginListeners> listeners,
	IMapSpawnsInitializer mapSpawnsInitializer) : BasePlugin
{
	public override string ModuleName => "CSPracticePlugin";
	public override string ModuleVersion => "0.0.28-beta";

	public override void Load(bool hotReload)
	{
		RegisterAllEventHandlers();
		RegisterAllListeners();

		// On a hot reload the map is already running, so OnMapStart does not fire.
		if (hotReload)
			mapSpawnsInitializer.Initialize(Server.MapName);
	}

	private void RegisterAllEventHandlers()
	{
		foreach (var handler in eventHandlers)
			RegisterAllAttributes(handler);
	}

	private void RegisterAllListeners()
	{
		foreach (var listener in listeners)
			RegisterAllAttributes(listener);
	}
}
