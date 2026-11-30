using System.Runtime.InteropServices;
using Avalonia.Threading;
using ShortcutDesktop.Services;
using ShortcutDesktop.ViewModels;
using ShortcutDesktop.Views;

namespace ShortcutDesktop;

public class App : Application
{
    private ISingleInstanceService? _singleInstance;
    private MainWindow? _window;
    private IClassicDesktopStyleApplicationLifetime? _desktop;
    private PosixSignalRegistration[] _signals = Array.Empty<PosixSignalRegistration>();

    public override void Initialize()
    {
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
        Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());

        // Botões com o mesmo tamanho de fonte dos títulos.
        var buttonStyle = new Avalonia.Styling.Style(x => Avalonia.Styling.Selectors.OfType(x, typeof(Avalonia.Controls.Button)));
        buttonStyle.Setters.Add(new Avalonia.Styling.Setter(Avalonia.Controls.Primitives.TemplatedControl.FontSizeProperty, 11.0));
        Styles.Add(buttonStyle);

        // Paleta de cores centralizada em Services/Constants.cs (ThemePalette).
        foreach (var (key, color) in Constants.ThemePalette)
            Resources[key] = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse(color));
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
        {
            base.OnFrameworkInitializationCompleted();
            return;
        }
        _desktop = desktop;

        var hidden = Environment.GetCommandLineArgs().Contains("--hidden");

        // Instância única: a nova tentativa pede que a existente apareça e sai.
        _singleInstance = new SingleInstanceService();
        if (!_singleInstance.TryAcquire())
        {
            if (!hidden) _singleInstance.NotifyExisting();
            Console.WriteLine("Shortcut Desktop: outra instância já está em execução.");
            Environment.Exit(0);
            return;
        }

        // O encerramento é explícito: janelas secundárias nunca fecham o programa.
        desktop.ShutdownMode = Avalonia.Controls.ShutdownMode.OnExplicitShutdown;

        var config = new ConfigService();
        config.Load();
        var processManager = new ProcessManager();
        var vm = new MainViewModel(config, new Launcher(processManager), processManager);

        _window = new MainWindow(vm);
        _window.Closed += (_, _) =>
        {
            _singleInstance?.Release();
            desktop.Shutdown();
        };

        _singleInstance.Listen(() => Dispatcher.UIThread.Post(ShowWindow));

        _signals = new[] { PosixSignal.SIGTERM, PosixSignal.SIGINT, PosixSignal.SIGHUP }
            .Select(s => PosixSignalRegistration.Create(s, ctx =>
            {
                ctx.Cancel = true;
                Dispatcher.UIThread.Post(() => _window?.Close());
            }))
            .ToArray();

        if (!hidden) ShowWindow();

        base.OnFrameworkInitializationCompleted();
    }

    private void ShowWindow()
    {
        if (_window == null || _desktop == null) return;
        _desktop.MainWindow ??= _window;
        if (!_window.IsVisible) _window.Show();
        if (_window.WindowState == Avalonia.Controls.WindowState.Minimized)
            _window.WindowState = Avalonia.Controls.WindowState.Normal;
        _window.Activate();
    }
}
