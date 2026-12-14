using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Events;
using CSPracticePlugin.Commands.Common;

namespace CSPracticePlugin.Events;

public class PlayerChatEventHandler(IChatCommandDispatcher chatCommandDispatcher) : IGameEventHandlers
{
	[GameEventHandler]
	public HookResult OnPlayerChat(EventPlayerChat @event, GameEventInfo info)
	{
		var player = Utilities.GetPlayerFromUserid(@event.Userid);
		if (player?.IsValid != true)
			return HookResult.Continue;

		return chatCommandDispatcher.TryExecute(player, @event.Text)
			? HookResult.Handled
			: HookResult.Continue;
	}
}
