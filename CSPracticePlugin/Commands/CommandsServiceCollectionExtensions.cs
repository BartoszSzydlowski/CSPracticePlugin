using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.Commands.Spawn;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Commands;

public static class CommandsServiceCollectionExtensions
{
	/// <summary>Registers the chat command dispatcher and every chat command.</summary>
	public static IServiceCollection AddChatCommands(this IServiceCollection services)
	{
		services.AddScoped<IChatCommandDispatcher, ChatCommandDispatcher>();

		// Each new chat command needs only one line here.
		services.AddScoped<IChatCommand, SpawnChatCommand>();
		return services;
	}
}
