using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Handlers;

namespace CSPracticePlugin.Commands.Spawn;

/// <summary>".ctspawn &lt;number&gt;": teleports the player to a counter-terrorist spawn, whatever team they are in.</summary>
public class CtSpawnChatCommand(ISpawnCommandHandler spawnCommandHandler) : SpawnChatCommandBase(spawnCommandHandler)
{
	public override IReadOnlyCollection<string> Names { get; } = ["ctspawn"];

	public override CsTeam GetSpawnTeam(CsTeam playerTeam) => CsTeam.CounterTerrorist;
}
