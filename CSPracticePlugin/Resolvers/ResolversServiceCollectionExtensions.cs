using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Resolvers;

public static class ResolversServiceCollectionExtensions
{
	/// <summary>Registers the resolver that picks the spawns provider of the current map.</summary>
	public static IServiceCollection AddResolvers(this IServiceCollection services)
	{
		services.AddScoped<IMapResolver, MapResolver>();
		return services;
	}
}
