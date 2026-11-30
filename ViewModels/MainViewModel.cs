using System.Collections.ObjectModel;
using System.Threading;
using ShortcutDesktop.Models;
using ShortcutDesktop.Services;

namespace ShortcutDesktop.ViewModels;

public class MainViewModel : ObservableObject, IDisposable
{
    private readonly IConfigService _config;
    private readonly ILauncher _launcher;
    private readonly IProcessManager _processManager;

    // Debounce de gravação: evita reescrever o JSON em disco a cada mudança rápida
    // (ex.: arrastar-e-soltar de várias entradas). O salvamento real ocorre após
    // 800 ms sem novas alterações. Use SaveNow() para forçar gravação imediata.
    private Timer? _saveTimer;
    private bool _disposed;

    public MainViewModel(IConfigService config, ILauncher launcher, IProcessManager processManager)
    {
        _config = config;
        _launcher = launcher;
        _processManager = processManager;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _saveTimer?.Change(Timeout.Infinite, Timeout.Infinite);
        _saveTimer?.Dispose();
        _saveTimer = null;
        // Garante gravação imediata ao descartar.
        _config.Save();
    }

    // Disparado quando abas ou entradas mudam; a janela redesenha.
    public event Action? Changed;

    private void SaveLater()
    {
        _saveTimer?.Change(Timeout.Infinite, Timeout.Infinite);
        _saveTimer = new Timer(_ => _config.Save(), null, 800, Timeout.Infinite);
    }

    public void SaveNow()
    {
        _saveTimer?.Change(Timeout.Infinite, Timeout.Infinite);
        _saveTimer?.Dispose();
        _saveTimer = null;
        _config.Save();
    }

    public AppConfig Config => _config.Config;
    public IConfigService ConfigService => _config;
    public ObservableCollection<Tab> Tabs => _config.Config.Tabs;
    public ObservableCollection<ProcessInfo> Processes => _processManager.Processes;

    public int SelectedTabIndex
    {
        get => _config.Config.SelectedTabIndex;
        set
        {
            var v = Math.Clamp(value, 0, Math.Max(0, Tabs.Count - 1));
            if (_config.Config.SelectedTabIndex == v) return;
            _config.Config.SelectedTabIndex = v;
            SaveLater();
            OnPropertyChanged(nameof(SelectedTabIndex));
            OnPropertyChanged(nameof(SelectedTab));
        }
    }

    public Tab SelectedTab => Tabs[Math.Clamp(SelectedTabIndex, 0, Tabs.Count - 1)];

    public bool KeepBelow
    {
        get => Config.KeepBelow;
        set { Config.KeepBelow = value; SaveLater(); }
    }

    public bool ShowInTaskbar
    {
        get => Config.ShowInTaskbar;
        set { Config.ShowInTaskbar = value; SaveLater(); }
    }

    public bool KillProcessesOnExit
    {
        get => Config.KillProcessesOnExit;
        set { Config.KillProcessesOnExit = value; SaveLater(); }
    }

    public double WindowOpacity
    {
        get => Config.WindowOpacity;
        set
        {
            Config.WindowOpacity = Math.Clamp(value, 0.3, 1);
            SaveLater();
        }
    }

    public bool StartWithSystem
    {
        get => Config.StartWithSystem;
        set
        {
            Config.StartWithSystem = value;
            SystemIntegration.SetAutostart(value);
            SaveLater();
        }
    }

    private void Notify() => Changed?.Invoke();

    public void NotifyChanged() => Notify();

    // ---------- Abas ----------
    public void AddTab(string name)
    {
        Tabs.Add(new Tab { Name = name });
        SelectedTabIndex = Tabs.Count - 1;
        SaveLater();
        Notify();
    }

    public void RenameTab(Tab tab, string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) return;
        tab.Name = newName.Trim();
        SaveLater();
        Notify();
    }

    public bool RemoveTab(Tab tab)
    {
        if (Tabs.Count <= 1) return false;
        var selected = SelectedTab;
        Tabs.Remove(tab);
        var idx = Tabs.IndexOf(selected);
        SelectedTabIndex = idx >= 0 ? idx : Math.Min(SelectedTabIndex, Tabs.Count - 1);
        SaveLater();
        Notify();
        return true;
    }

    public void ReorderTabs(int oldIndex, int newIndex)
    {
        if (oldIndex < 0 || oldIndex >= Tabs.Count) return;
        newIndex = Math.Clamp(newIndex, 0, Tabs.Count - 1);
        if (oldIndex == newIndex) return;
        var selected = SelectedTab;
        Tabs.Move(oldIndex, newIndex);
        SelectedTabIndex = Tabs.IndexOf(selected);
        SaveLater();
        Notify();
    }

    // ---------- Entradas ----------
    public void AddEntry(Entry entry)
    {
        PersistScript(entry);
        SelectedTab.Entries.Add(entry);
        SaveLater();
        Notify();
    }

    public void UpdateEntry(Entry target, Entry edited)
    {
        target.Name = edited.Name;
        target.Path = edited.Path;
        target.Type = edited.Type;
        target.Content = edited.Content;
        target.RunBackground = edited.RunBackground;
        PersistScript(target);
        SaveLater();
        Notify();
    }

    private void PersistScript(Entry entry)
    {
        if (entry.Type != EntryType.Script) return;
        try { _config.SaveScript(entry); }
        catch (Exception ex) { Console.WriteLine($"Falha ao gravar script: {ex.Message}"); }
    }

    public void RemoveEntry(Entry entry)
    {
        foreach (var t in Tabs) t.Entries.Remove(entry);
        SaveLater();
        Notify();
    }

    public void MoveEntry(Tab tab, int oldIndex, int newIndex)
    {
        if (oldIndex < 0 || oldIndex >= tab.Entries.Count) return;
        newIndex = Math.Clamp(newIndex, 0, tab.Entries.Count - 1);
        if (oldIndex == newIndex) return;
        tab.Entries.Move(oldIndex, newIndex);
        SaveLater();
        Notify();
    }

    public void MoveEntryToTab(Entry entry, Tab source, Tab target)
    {
        if (source == target) return;
        source.Entries.Remove(entry);
        target.Entries.Add(entry);
        SaveLater();
        Notify();
    }

    public static bool IsValid(Entry e) =>
        (e.Type == EntryType.Script && !string.IsNullOrEmpty(e.Content))
        || System.IO.File.Exists(e.Path) || System.IO.Directory.Exists(e.Path);

    // Remove atalhos quebrados; retorna quantos foram removidos.
    public int RemoveInvalid(Tab? only = null)
    {
        var removed = 0;
        foreach (var tab in only == null ? Tabs.ToArray() : new[] { only })
        {
            foreach (var e in tab.Entries.Where(e => !IsValid(e)).ToArray())
            {
                tab.Entries.Remove(e);
                removed++;
            }
        }
        if (removed > 0) { _config.Save(); Notify(); }
        return removed;
    }

    // Retorna mensagem de erro/aviso ou null.
    public string? Open(Entry entry)
    {
        if (!IsValid(entry))
        {
            var name = entry.DisplayName;
            RemoveEntry(entry);
            return $"\"{name}\" não existe mais e foi removido da lista.";
        }

        if (entry.Type == EntryType.Script && !System.IO.File.Exists(entry.Path))
            PersistScript(entry);

        return _launcher.Open(entry);
    }

    public void SaveWindowState(double x, double y, double w, double h)
    {
        Config.WindowX = x;
        Config.WindowY = y;
        Config.WindowWidth = w;
        Config.WindowHeight = h;
        _config.Save();
    }

    public void KillProcess(ProcessInfo info) => _processManager.KillProcess(info);
    public void KillAllProcesses() => _processManager.KillAll();

    public void Shutdown()
    {
        if (Config.KillProcessesOnExit) _processManager.KillAll();
        else _processManager.DetachAll();
    }
}
