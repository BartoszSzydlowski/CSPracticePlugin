namespace CSPracticePlugin.State;

/// <summary>The map currently played, shared by every class that needs it.</summary>
public interface IMapContext
{
	string MapName { get; set; }
}
