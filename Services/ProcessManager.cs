using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Threading;
using ShortcutDesktop.Models;

namespace ShortcutDesktop.Services;

public interface IProcessManager
{
    ObservableCollection<ProcessInfo> Processes { get; }
    void Register(Process process, ProcessKind kind, string name, string command);
    void KillProcess(ProcessInfo info);
    void KillAll();
    void DetachAll();
}

public class ProcessManager : IProcessManager
{
    public ObservableCollection<ProcessInfo> Processes { get; } = new();

    public void Register(Process process, ProcessKind kind, string name, string command)
    {
        var info = new ProcessInfo
        {
            Pid = process.Id,
            Name = name,
            Command = command,
            Kind = kind,
            Process = process
        };
        Processes.Add(info);

        process.EnableRaisingEvents = true;
        process.Exited += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            info.State = "encerrado";
            Processes.Remove(info);
        });
    }

    public void KillProcess(ProcessInfo info)
    {
        // Roda em background para não travar a UI com WaitForExit síncrono.
        _ = Task.Run(() =>
        {
            try
            {
                if (info.Process is { HasExited: false } p)
                {
                    p.Kill(entireProcessTree: true);
                    p.WaitForExit(1000);
                }
            }
            catch { }
            finally
            {
                Dispatcher.UIThread.Post(() =>
                {
                    info.State = "encerrado";
                    Processes.Remove(info);
                });
            }
        });
    }

    public void KillAll()
    {
        foreach (var p in Processes.ToArray()) KillProcess(p);
    }

    public void DetachAll()
    {
        Dispatcher.UIThread.Post(() =>
        {
            foreach (var p in Processes)
            {
                try { p.Process?.Dispose(); } catch { }
            }
            Processes.Clear();
        });
    }
}
