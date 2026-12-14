namespace CSPracticePlugin.Handlers;

public interface IMapSpawnsInitializer
{
	/// <summary>Remembers the map and loads its spawns, if the plugin knows them.</summary>
	void Initialize(string mapName);
}
