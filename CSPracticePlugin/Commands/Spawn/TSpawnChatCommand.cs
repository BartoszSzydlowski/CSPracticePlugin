using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Handlers;

namespace CSPracticePlugin.Commands.Spawn;

/// <summary>".tspawn &lt;number&gt;": teleports the player to a terrorist spawn, whatever team they are in.</summary>
public class TSpawnChatCommand(ISpawnCommandHandler spawnCommandHandler) : SpawnChatCommandBase(spawnCommandHandler)
{
	public override IReadOnlyCollection<string> Names { get; } = ["tspawn"];

	public override CsTeam GetSpawnTeam(CsTeam playerTeam) => CsTeam.Terrorist;
}
