using Microsoft.Extensions.DependencyInjection;

namespace TaskTracker;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        ConfigureServices(services);

        using var serviceProvider = services.BuildServiceProvider();
        var mainForm = serviceProvider.GetRequiredService<MainForm>();
        Application.Run(mainForm);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Repositories: file-based data access.
        services.AddSingleton<ITaskRepository, TaskRepository>();
        services.AddSingleton<ISettingsRepository, SettingsRepository>();

        // Services: business logic and orchestration.
        services.AddSingleton<ITaskService, TaskService>();
        services.AddSingleton<ISettingsService, SettingsService>();

        // UI
        services.AddSingleton<MainForm>();
    }
}
