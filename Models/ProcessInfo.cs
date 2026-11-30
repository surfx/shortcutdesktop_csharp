using System.Collections.ObjectModel;

namespace ShortcutDesktop.Models;

public enum ProcessKind { Audio, Script }

public class ProcessInfo : ObservableObject
{
    public int Pid { get; set; }
    public string Name { get; set; } = "";
    public string Command { get; set; } = "";
    public ProcessKind Kind { get; set; }

    private string _state = "rodando";
    public string State
    {
        get => _state;
        set => Set(ref _state, value);
    }

    public DateTime StartedAt { get; set; } = DateTime.Now;

    internal System.Diagnostics.Process? Process { get; set; }
}
