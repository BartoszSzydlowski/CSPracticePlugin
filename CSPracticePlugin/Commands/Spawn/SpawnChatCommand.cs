using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Handlers;

namespace CSPracticePlugin.Commands.Spawn;

/// <summary>".spawn &lt;number&gt;": teleports the player to a spawn of the team they are in.</summary>
public class SpawnChatCommand(ISpawnCommandHandler spawnCommandHandler) : SpawnChatCommandBase(spawnCommandHandler)
{
	public override IReadOnlyCollection<string> Names { get; } = ["spawn"];

	public override CsTeam GetSpawnTeam(CsTeam playerTeam) => playerTeam;
}
