using BookOS.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace BookOS.Services.Database;

// The database module: one DatabaseService per Core generation. It keeps no
// state that matters (files are read again when they change), so a Core reload
// loses nothing. Its "db.*" calls are registered by Core (Core.DatabaseCalls.cs);
// the panel that shows it is BookOS.Gui.Panels\Database.
public static class DatabaseServiceCollectionExtensions {
	public static IServiceCollection AddBookOSDatabase(this IServiceCollection services) {
		services.AddSingleton(provider => new DatabaseService(provider.GetRequiredService<AppPaths>().GlobalRoot));
		return services;
	}
}
