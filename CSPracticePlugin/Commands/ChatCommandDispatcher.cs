using CounterStrikeSharp.API.Core;
using Microsoft.Extensions.Logging;

namespace CSPracticePlugin.Commands;

public class ChatCommandDispatcher : IChatCommandDispatcher
{
	private readonly Dictionary<string, IChatCommand> _commands = new(StringComparer.OrdinalIgnoreCase);
	private readonly ILogger<ChatCommandDispatcher> _logger;

	public ChatCommandDispatcher(IEnumerable<IChatCommand> commands, ILogger<ChatCommandDispatcher> logger)
	{
		_logger = logger;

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

		// Only registered commands reach this point: ordinary chat never gets logged.
		var commandText = text!.Trim();

		if (!resolved.ArgumentsValid)
		{
			_logger.LogInformation("{Player} ({SteamId}) used '{Command}' with wrong arguments",
				player.PlayerName, player.SteamID, commandText);
			player.PrintToChat($"Wrong arguments. Usage: '{resolved.Command.Usage}'");
			return true;
		}

		_logger.LogInformation("{Player} ({SteamId}) used '{Command}'",
			player.PlayerName, player.SteamID, commandText);
		resolved.Command.Execute(player, resolved.Arguments);
		return true;
	}
}
