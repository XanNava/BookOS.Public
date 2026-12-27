using Microsoft.Extensions.DependencyInjection;

namespace BookOS.Services.Connections;

// The only place the connections module's interfaces are bound to classes (compare AddBookOSNightreign).
public static class ConnectionsServiceCollectionExtensions {
	public static IServiceCollection AddBookOSConnections(this IServiceCollection services) {
		services.AddSingleton<ConnectionVault>();
		services.AddSingleton<ConnectionConfig>();
		services.AddSingleton<NetHealth>();
		services.AddSingleton<PageDataToken>();
		services.AddSingleton<PageDataStore>();
		services.AddSingleton<PageDataReceiver>();
		services.AddBookOSRouters();
		return services;
	}
}
