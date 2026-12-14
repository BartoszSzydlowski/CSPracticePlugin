using System.Reflection;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Events;
using CSPracticePlugin.Events;
using CSPracticePlugin.IoC;
using CSPracticePlugin.Listeners;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Tests;

/// <summary>
/// Checks what would otherwise only fail when the server loads the plugin:
/// that the container can build it, and that every handler method has the
/// shape CounterStrikeSharp's RegisterAllAttributes expects.
/// </summary>
[TestClass]
public class PluginCompositionTests
{
	private static ServiceProvider BuildProvider()
	{
		// Mirrors what CounterStrikeSharp does: the plugin class, logging, then our ConfigureServices.
		var services = new ServiceCollection();
		services.AddSingleton<MainPlugin>();
		services.AddLogging();
		new DependencyInjection().ConfigureServices(services);
		return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
	}

	[TestMethod]
	public void Container_CanResolveEveryMainPluginDependency()
	{
		// ValidateOnBuild throws when any registered service, MainPlugin included, has a
		// dependency the container cannot provide. MainPlugin itself is not created:
		// BasePlugin's constructor calls the server's native API, which tests do not have.
		using var provider = BuildProvider();
	}

	[TestMethod]
	public void EventHandlers_HavePublicGameEventMethodsWithValidSignature()
	{
		using var provider = BuildProvider();
		using var scope = provider.CreateScope();
		var handlers = scope.ServiceProvider.GetServices<IGameEventHandlers>().ToList();

		Assert.IsTrue(handlers.Count > 0);
		foreach (var handler in handlers)
		{
			var methods = handler.GetType().GetMethods()
				.Where(m => m.GetCustomAttribute<GameEventHandlerAttribute>() != null)
				.ToList();

			Assert.IsTrue(methods.Count > 0, $"{handler.GetType().Name} has no public [GameEventHandler] method.");
			foreach (var method in methods)
			{
				var eventType = method.GetParameters().FirstOrDefault()?.ParameterType;
				Assert.IsTrue(eventType?.IsSubclassOf(typeof(GameEvent)) == true,
					$"{handler.GetType().Name}.{method.Name}: the first parameter must be a game event.");

				// Throws when the signature does not match, as it would on the server.
				Delegate.CreateDelegate(typeof(BasePlugin.GameEventHandler<>).MakeGenericType(eventType!), handler, method);
			}
		}
	}

	[TestMethod]
	public void Listeners_HavePublicListenerMethodsWithValidSignature()
	{
		using var provider = BuildProvider();
		using var scope = provider.CreateScope();
		var listeners = scope.ServiceProvider.GetServices<IPluginListeners>().ToList();

		Assert.IsTrue(listeners.Count > 0);
		foreach (var listener in listeners)
		{
			var methods = listener.GetType().GetMethods()
				.Where(m => m.GetCustomAttribute(typeof(ListenerHandlerAttribute<>)) != null)
				.ToList();

			Assert.IsTrue(methods.Count > 0, $"{listener.GetType().Name} has no public [ListenerHandler<T>] method.");
			foreach (var method in methods)
			{
				var delegateType = method.GetCustomAttribute(typeof(ListenerHandlerAttribute<>))!
					.GetType().GetGenericArguments().First();

				// Throws when the signature does not match, as it would on the server.
				Delegate.CreateDelegate(delegateType, listener, method);
			}
		}
	}
}
