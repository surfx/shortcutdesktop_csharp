global using System;
global using Avalonia;
global using Avalonia.Controls.ApplicationLifetimes;

using ShortcutDesktop;

// Ponto de entrada da aplicação (estilo Classic Desktop).
public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
