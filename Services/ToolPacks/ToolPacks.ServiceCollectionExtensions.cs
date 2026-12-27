using BookOS.Services.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace BookOS.Services.ToolPacks;

// Everything tool packs need, registered by the service itself so Core
// only has to call AddBookOSToolPacks(). Core's SystemShell reads
// IToolPackStore for "?" completion.
public static class ToolPackServiceCollectionExtensions {
	public static IServiceCollection AddBookOSToolPacks(
		this IServiceCollection services) {

		services.AddSingleton<IToolPackStore, ToolPackStore>();
		services.AddSingleton<ToolPackLearner>();
		services.AddSingleton<IServiceCommandLayer, ToolPackCommandLayer>();

		return services;
	}
}
