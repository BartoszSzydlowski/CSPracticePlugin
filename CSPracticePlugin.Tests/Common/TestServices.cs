using CSPracticePlugin.IoC;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Tests.Common;

/// <summary>Builds the plugin's container the way CounterStrikeSharp does.</summary>
public static class TestServices
{
	public static ServiceProvider Build()
	{
		var services = new ServiceCollection();
		services.AddSingleton<MainPlugin>();
		services.AddLogging();
		new DependencyInjection().ConfigureServices(services);
		return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
	}
}
