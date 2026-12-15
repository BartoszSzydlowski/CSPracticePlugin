using CSPracticePlugin.Commands.Common;

namespace CSPracticePlugin.Tests.Commands;

[TestClass]
public class ChatCommandParserTests
{
	[DataRow(".spawn 3", "spawn", "3")]
	[DataRow(".spawn", "spawn", "")]
	[DataRow(".SPAWN 3", "SPAWN", "3")]
	[DataRow("  .spawn   3  ", "spawn", "3")]
	[DataRow(".spawn\t3", "spawn", "3")]
	[DataRow(".spawn 1 2", "spawn", "1 2")]
	[DataRow(".spawn  a   b ", "spawn", "a   b")]
	[DataRow(".ct_spawn2 x", "ct_spawn2", "x")]
	[DataRow(".sadasd", "sadasd", "")]
	[TestMethod]
	public void TryParse_Command_SplitsNameAndTrimmedArguments(string text, string expectedName, string expectedArguments)
	{
		Assert.IsTrue(ChatCommandParser.TryParse(text, out var name, out var arguments));
		Assert.AreEqual(expectedName, name);
		Assert.AreEqual(expectedArguments, arguments);
	}

	[DataRow(null)]
	[DataRow("")]
	[DataRow("   ")]
	[DataRow("spawn 3")]
	[DataRow("!spawn 3")]
	[DataRow("/spawn 3")]
	[DataRow(".")]
	[DataRow("...")]
	[DataRow(". spawn 3")]
	[DataRow(".spawn!")]
	[DataRow(".spawn-3")]
	[DataRow(".spąwn 3")]
	[TestMethod]
	public void TryParse_NotACommand_ReturnsFalseWithEmptyOutputs(string? text)
	{
		Assert.IsFalse(ChatCommandParser.TryParse(text, out var name, out var arguments));
		Assert.AreEqual(string.Empty, name);
		Assert.AreEqual(string.Empty, arguments);
	}

	[TestMethod]
	public void Prefix_IsDot()
	{
		Assert.AreEqual('.', ChatCommandParser.Prefix);
	}
}
