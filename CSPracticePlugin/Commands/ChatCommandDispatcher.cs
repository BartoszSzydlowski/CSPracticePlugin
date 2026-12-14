using CounterStrikeSharp.API.Core;

namespace CSPracticePlugin.Commands;

public class ChatCommandDispatcher : IChatCommandDispatcher
{
	private readonly Dictionary<string, IChatCommand> _commands = new(StringComparer.OrdinalIgnoreCase);

	public ChatCommandDispatcher(IEnumerable<IChatCommand> commands)
	{
		foreach (var command in commands)
		{
			foreach (var name in command.Names)
			{
				if (!_commands.TryAdd(name, command))
				{
					throw new InvalidOperationException(
						$"Chat command name '{name}' is registered by both {_commands[name].GetType().Name} and {command.GetType().Name}.");
				}
			}
		}
	}

	public ResolvedChatCommand? Resolve(string? text)
	{
		if (!ChatCommandParser.TryParse(text, out var name, out var arguments))
			return null;

		if (!_commands.TryGetValue(name, out var command))
			return null;

		return new ResolvedChatCommand(command, command.ArgumentsPattern.Match(arguments));
	}

	public bool TryExecute(CCSPlayerController player, string? text)
	{
		var resolved = Resolve(text);
		if (resolved is null)
			return false;

		if (!resolved.ArgumentsValid)
		{
			player.PrintToChat($"Wrong arguments. Usage: '{resolved.Command.Usage}'");
			return true;
		}

		resolved.Command.Execute(player, resolved.Arguments);
		return true;
	}
}
