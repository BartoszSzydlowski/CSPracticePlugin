using CSPracticePlugin.Commands.Common;
using CSPracticePlugin.IoC;
using Microsoft.Extensions.DependencyInjection;

namespace CSPracticePlugin.Commands;

public static class CommandsServiceCollectionExtensions
{
	/// <summary>Registers the chat command dispatcher and every chat command.</summary>
	public static IServiceCollection AddChatCommands(this IServiceCollection services)
	{
		services.AddScoped<IChatCommandDispatcher, ChatCommandDispatcher>();

		// Every IChatCommand class is found by scanning: a new command needs no line here.
		services.AddScopedImplementationsOf<IChatCommand>();
		return services;
	}
}
