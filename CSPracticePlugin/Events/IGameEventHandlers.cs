namespace CSPracticePlugin.Events;

/// <summary>
/// Marks a class whose public methods with [GameEventHandler] the plugin registers on load.
/// To add one, implement this interface and register the class in DependencyInjection.
/// The methods must be public: CounterStrikeSharp only looks at public methods.
/// </summary>
public interface IGameEventHandlers;
