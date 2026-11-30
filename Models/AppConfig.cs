using System.Collections.ObjectModel;

namespace ShortcutDesktop.Models;

public class AppConfig : ObservableObject
{
    public double WindowX { get; set; } = 100;
    public double WindowY { get; set; } = 100;
    public double WindowWidth { get; set; } = 960;
    public double WindowHeight { get; set; } = 700;

    public bool KeepBelow { get; set; } = true;
    public bool StartWithSystem { get; set; } = false;
    public bool KillProcessesOnExit { get; set; } = true;
    public bool ShowInTaskbar { get; set; } = false;
    public double WindowOpacity { get; set; } = 1;

    public int SelectedTabIndex { get; set; } = 0;
    public ObservableCollection<Tab> Tabs { get; set; } = new();
}
