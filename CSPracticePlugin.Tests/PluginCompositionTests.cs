using System.Reflection;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Events;
using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.Events;
using CSPracticePlugin.IoC;
using CSPracticePlugin.Listeners;
using CSPracticePlugin.MapProvider.Common;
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
	private static ServiceProvider BuildProvider() => TestServices.Build();

	[TestMethod]
	public void Container_CanResolveEveryMainPluginDependency()
	{
		// ValidateOnBuild throws when any registered service, MainPlugin included, has a
		// dependency the container cannot provide. MainPlugin itself is not created:
		// BasePlugin's constructor calls the server's native API, which tests do not have.
		using var provider = BuildProvider();
	}

	// The interfaces that gain a new class with every new command, map, event or listener.
	[DataRow(typeof(IChatCommand))]
	[DataRow(typeof(IBaseSpawnsProvider))]
	[DataRow(typeof(IGameEventHandlers))]
	[DataRow(typeof(IPluginListeners))]
	[TestMethod]
	public void EveryImplementation_IsRegistered(Type serviceType)
	{
		var services = new ServiceCollection();
		new DependencyInjection().ConfigureServices(services);
		var registered = services
			.Where(d => d.ServiceType == serviceType)
			.Select(d => d.ImplementationType)
			.ToHashSet();

		var implementations = typeof(MainPlugin).Assembly.GetTypes()
			.Where(t => t is { IsClass: true, IsAbstract: false } && serviceType.IsAssignableFrom(t))
			.ToList();

		Assert.IsTrue(implementations.Count > 0, $"No class implements {serviceType.Name}.");
		foreach (var implementation in implementations)
		{
			Assert.IsTrue(registered.Contains(implementation),
				$"{implementation.Name} implements {serviceType.Name} but is not registered in its module's *ServiceCollectionExtensions.");
		}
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
