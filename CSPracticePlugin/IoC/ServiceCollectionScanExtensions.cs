using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.IoC;

/// <summary>
/// Registration by assembly scanning, with Scrutor. CounterStrikeSharp depends on
/// Scrutor and shares its copy with plugins, so the plugin ships no extra DLL.
/// </summary>
internal static class ServiceCollectionScanExtensions
{
	/// <summary>
	/// Registers, as scoped <typeparamref name="TService"/>, every non-abstract class in the
	/// plugin assembly that implements it, so a new implementation needs no registration line.
	/// </summary>
	public static IServiceCollection AddScopedImplementationsOf<TService>(this IServiceCollection services)
		where TService : class
	{
		return services.Scan(scan => scan
			.FromAssemblyOf<MainPlugin>()
			.AddClasses(classes => classes.AssignableTo<TService>(), publicOnly: false)
			.As<TService>()
			.WithScopedLifetime());
	}
}
