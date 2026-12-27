using Microsoft.Extensions.DependencyInjection;

using BookOS.Shared;

namespace BookOS.Core;

// Registration grouped by concern, the same convention ASP.NET Core apps
// use (AddControllers(), AddSwaggerGen(), ...) - keeps CoreEntryPoint.Create
// itself readable as the app grows. Service modules own their own
// registration (AddBookOSFolderServices in BookOS.Services.Automation,
// AddBookOSAi in BookOS.Services.AI).
internal static class ServiceCollectionExtensions {
	public static IServiceCollection AddBookOSShared(
		this IServiceCollection services,
		AppPaths paths) {

		services.AddSingleton(paths);
		services.AddSingleton<IStateStore, StateStore>();
		services.AddSingleton<IOutputWriter, ConsoleOutputWriter>();
		services.AddSingleton<IAppLog, FileAppLog>();

		return services;
	}

	public static IServiceCollection AddBookOSCore(
		this IServiceCollection services) {

		services.AddSingleton<CommandCatalog>();
		services.AddSingleton<CurrentFolderState>();

		// Service layers get the same instance, read-only, through the contract.
		services.AddSingleton<ICurrentFolder>(provider =>
			provider.GetRequiredService<CurrentFolderState>());

		services.AddSingleton<ActiveLayerState>();
		services.AddSingleton<SystemShell>();
		services.AddSingleton<CommandDispatcher>();
		services.AddSingleton<CommandLayer>();
		services.AddSingleton<IVersionStore, VersionStore>();
		services.AddSingleton<UndoHistory>();
		services.AddSingleton<TerminalLog>();
		services.AddSingleton<CommandPlanner>();
		services.AddSingleton<AiAsker>();

		// Named calls (ICoreCalls): one ICallHandler per capability. Adding
		// one here is all a new panel capability needs - no GUI restart.
		services.AddSingleton<CallDispatcher>();
		services.AddSingleton<ICallHandler, ListCallsHandler>();
		services.AddSingleton<ICallHandler, AskAiCallHandler>();
		services.AddSingleton<ICallHandler, AiStepCallHandler>();
		services.AddSingleton<ICallHandler, BudgetCallHandler>();
		services.AddSingleton<ICallHandler, ChatCallHandler>();
		services.AddSingleton<ICallHandler, TerminalGroupCallHandler>();
		services.AddSingleton<ICallHandler, DesktopCallHandler>();
		services.AddBookOSDatabaseCalls();
		services.AddBookOSConnectionCalls();

		return services;
	}

	// The shell layer's own command groups. Service command layers are
	// not registered here: each service registers its IServiceCommandLayer
	// itself, and CommandCatalog/CommandDispatcher pick them all up.
	public static IServiceCollection AddBookOSCommandHandlers(
		this IServiceCollection services) {

		services.AddSingleton<ICommandHandler, CoreCommandHandlers>();
		services.AddSingleton<ICommandHandler, LifecycleCommandHandlers>();
		services.AddSingleton<ICommandHandler, FileCommandHandlers>();

		return services;
	}
}
