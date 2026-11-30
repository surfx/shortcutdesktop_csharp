using Microsoft.Extensions.DependencyInjection;
using ShortcutDesktop.Services;
using ShortcutDesktop.ViewModels;

namespace ShortcutDesktop;

public static class AppHost
{
    public static ServiceProvider Services { get; private set; } = null!;

    public static void Build()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IConfigService, ConfigService>();
        services.AddSingleton<IProcessManager, ProcessManager>();
        services.AddSingleton<ILauncher, Launcher>();
        services.AddSingleton<MainViewModel>();

        Services = services.BuildServiceProvider();
    }
}
