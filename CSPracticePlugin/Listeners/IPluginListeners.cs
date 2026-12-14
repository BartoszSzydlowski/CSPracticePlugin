namespace CSPracticePlugin.Listeners;

/// <summary>
/// Marks a class whose public methods with [ListenerHandler&lt;T&gt;] the plugin registers on load.
/// To add one, implement this interface and register the class in DependencyInjection.
/// The methods must be public: CounterStrikeSharp only looks at public methods.
/// </summary>
public interface IPluginListeners;
