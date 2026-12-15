using System.Text.RegularExpressions;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.Commands.Spawn;
using CSPracticePlugin.Handlers;
using Microsoft.Extensions.Logging.Abstractions;

namespace CSPracticePlugin.Tests.Commands;

[TestClass]
public class ChatCommandDispatcherTests
{
	private readonly ChatCommandDispatcher _dispatcher =
		new(
			[
				new SpawnChatCommand(new FakeSpawnCommandHandler()),
				new TSpawnChatCommand(new FakeSpawnCommandHandler()),
				new CtSpawnChatCommand(new FakeSpawnCommandHandler()),
			],
			NullLogger<ChatCommandDispatcher>.Instance);

	[DataRow(".spawn 3", "3")]
	[DataRow(".SPAWN 3", "3")]
	[DataRow("  .spawn    10  ", "10")]
	[DataRow(".spawn 0", "0")]
	[DataRow(".spawn 999", "999")]
	[TestMethod]
	public void Resolve_SpawnWithNumber_ArgumentsValid(string text, string expectedNumber)
	{
		var resolved = _dispatcher.Resolve(text);

		Assert.IsNotNull(resolved);
		Assert.IsInstanceOfType<SpawnChatCommand>(resolved.Command);
		Assert.IsTrue(resolved.ArgumentsValid);
		Assert.AreEqual(expectedNumber, resolved.Arguments.Groups["number"].Value);
	}

	[DataRow(".spawn 3", typeof(SpawnChatCommand), ".spawn <number>")]
	[DataRow(".tspawn 3", typeof(TSpawnChatCommand), ".tspawn <number>")]
	[DataRow(".ctspawn 3", typeof(CtSpawnChatCommand), ".ctspawn <number>")]
	[DataRow(".TSpawn 3", typeof(TSpawnChatCommand), ".tspawn <number>")]
	[DataRow(".CTSPAWN 3", typeof(CtSpawnChatCommand), ".ctspawn <number>")]
	[TestMethod]
	public void Resolve_SpawnCommands_FindTheirCommand(string text, Type expectedCommand, string expectedUsage)
	{
		var resolved = _dispatcher.Resolve(text);

		Assert.IsNotNull(resolved);
		Assert.IsInstanceOfType(resolved.Command, expectedCommand);
		Assert.IsTrue(resolved.ArgumentsValid);
		Assert.AreEqual(expectedUsage, resolved.Command.Usage);
	}

	[DataRow(CsTeam.Terrorist, CsTeam.Terrorist, CsTeam.Terrorist, CsTeam.CounterTerrorist)]
	[DataRow(CsTeam.CounterTerrorist, CsTeam.CounterTerrorist, CsTeam.Terrorist, CsTeam.CounterTerrorist)]
	[DataRow(CsTeam.Spectator, CsTeam.Spectator, CsTeam.Terrorist, CsTeam.CounterTerrorist)]
	[DataRow(CsTeam.None, CsTeam.None, CsTeam.Terrorist, CsTeam.CounterTerrorist)]
	[TestMethod]
	public void SpawnCommands_PickTheirSpawnTeam(CsTeam playerTeam, CsTeam spawn, CsTeam tSpawn, CsTeam ctSpawn)
	{
		var handler = new FakeSpawnCommandHandler();

		Assert.AreEqual(spawn, new SpawnChatCommand(handler).GetSpawnTeam(playerTeam));
		Assert.AreEqual(tSpawn, new TSpawnChatCommand(handler).GetSpawnTeam(playerTeam));
		Assert.AreEqual(ctSpawn, new CtSpawnChatCommand(handler).GetSpawnTeam(playerTeam));
	}

	[DataRow(".spawn")]
	[DataRow(".spawn abc")]
	[DataRow(".spawn 1 2")]
	[DataRow(".spawn -1")]
	[DataRow(".spawn 1.5")]
	[DataRow(".spawn 1000")]
	[DataRow(".spawn ٣")] // Arabic-Indic digit: \d would accept it, int.Parse would not
	[TestMethod]
	public void Resolve_SpawnWithBadArguments_ArgumentsInvalid(string text)
	{
		var resolved = _dispatcher.Resolve(text);

		Assert.IsNotNull(resolved);
		Assert.IsFalse(resolved.ArgumentsValid);
	}

	[DataRow(null)]
	[DataRow("")]
	[DataRow("   ")]
	[DataRow("hello")]
	[DataRow("spawn 3")]
	[DataRow("!spawn 3")]
	[DataRow(".spawn3")]
	[DataRow(".unknown 3")]
	[DataRow(".")]
	[TestMethod]
	public void Resolve_NotARegisteredCommand_ReturnsNull(string? text)
	{
		Assert.IsNull(_dispatcher.Resolve(text));
	}

	// Messages that get logged as a command attempt, known or not.
	[DataRow(".spawn 2")]
	[DataRow(".sadasd")]
	[DataRow("  .spawn 2")]
	[DataRow(".")]
	[DataRow("...")]
	[DataRow(". spawn")]
	[TestMethod]
	public void StartsWithPrefix_CommandAttempt_True(string text)
	{
		Assert.IsTrue(ChatCommandParser.StartsWithPrefix(text));
	}

	// Ordinary chat: never logged.
	[DataRow(null)]
	[DataRow("")]
	[DataRow("   ")]
	[DataRow("hello")]
	[DataRow("gg.")]
	[DataRow("!spawn 2")]
	[TestMethod]
	public void StartsWithPrefix_OrdinaryChat_False(string? text)
	{
		Assert.IsFalse(ChatCommandParser.StartsWithPrefix(text));
	}

	[TestMethod]
	public void Constructor_DuplicateName_Throws()
	{
		var first = new FakeChatCommand("spawn", "sp");
		var second = new FakeChatCommand("SP");

		Assert.ThrowsExactly<InvalidOperationException>(() => new ChatCommandDispatcher([first, second], NullLogger<ChatCommandDispatcher>.Instance));
	}

	[TestMethod]
	public void Resolve_Alias_FindsSameCommand()
	{
		var command = new FakeChatCommand("tspawn", "ts");
		var dispatcher = new ChatCommandDispatcher([command], NullLogger<ChatCommandDispatcher>.Instance);

		Assert.AreSame(command, dispatcher.Resolve(".ts")?.Command);
		Assert.AreSame(command, dispatcher.Resolve(".tspawn")?.Command);
	}

	private sealed class FakeChatCommand(params string[] names) : IChatCommand
	{
		public IReadOnlyCollection<string> Names => names;
		public string Usage => "." + names[0];
		public Regex ArgumentsPattern { get; } = new("^$");
		public void Execute(CCSPlayerController player, Match arguments) { }
	}

	private sealed class FakeSpawnCommandHandler : ISpawnCommandHandler
	{
		public Dictionary<int, Vector> TSpawnCoordinates { get; set; } = [];
		public Dictionary<int, Vector> CTSpawnCoordinates { get; set; } = [];
		public Vector? GetSpawn(CsTeam team, int spawnNumber) => null;
		public void TeleportToSpawn(CCSPlayerController player, CsTeam team, int spawnNumber) { }
	}
}
