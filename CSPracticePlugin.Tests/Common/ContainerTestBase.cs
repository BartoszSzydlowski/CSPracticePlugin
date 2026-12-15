using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Tests.Common;

/// <summary>
/// Base for tests that need the plugin's real DI container. Before each test it builds the
/// container the way CounterStrikeSharp does and opens the scope the plugin lives in; after
/// the test it disposes both. MSTest runs this [TestInitialize] before a subclass's own one
/// and this [TestCleanup] after it, so a subclass can use <see cref="Services"/> in its setup.
/// </summary>
public abstract class ContainerTestBase
{
	private ServiceProvider _container = default!;
	private IServiceScope _scope = default!;

	/// <summary>The services of the plugin's scope; scoped services are the same instance within a test.</summary>
	protected IServiceProvider Services => _scope.ServiceProvider;

	protected T GetService<T>() where T : notnull => Services.GetRequiredService<T>();

	protected IEnumerable<T> GetServices<T>() => Services.GetServices<T>();

	[TestInitialize]
	public void InitializeContainer()
	{
		_container = TestServices.Build();
		_scope = _container.CreateScope();
	}

	[TestCleanup]
	public void DisposeContainer()
	{
		_scope.Dispose();
		_container.Dispose();
	}
}
