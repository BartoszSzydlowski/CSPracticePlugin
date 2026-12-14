using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CSPracticePlugin.Handlers;
using static CounterStrikeSharp.API.Core.Listeners;

namespace CSPracticePlugin.Listeners;

public class MapStartListener(IMapSpawnsInitializer mapSpawnsInitializer) : IPluginListeners
{
	[ListenerHandler<OnMapStart>]
	public void OnMapStart(string mapName)
	{
		mapSpawnsInitializer.Initialize(mapName);
	}
}
