using System.Diagnostics;
using ShortcutDesktop.Models;

namespace ShortcutDesktop.Services;

public interface ILauncher
{
    // Retorna uma mensagem de erro, ou null em caso de sucesso.
    string? Open(Entry entry);
}

public class Launcher : ILauncher
{
    private readonly IProcessManager _processManager;

    public Launcher(IProcessManager processManager)
    {
        _processManager = processManager;
    }

    public string? Open(Entry entry)
    {
        try
        {
            switch (entry.Type)
            {
                case EntryType.Folder:
                case EntryType.AudioFile:
                case EntryType.TextFile:
                case EntryType.ScriptExternal:
                    return Start("xdg-open", entry.Path);
                case EntryType.Script:
                    return OpenScript(entry);
                default:
                    return Start("xdg-open", entry.Path);
            }
        }
        catch (Exception ex)
        {
            return $"Falha ao abrir \"{entry.DisplayName}\": {ex.Message}";
        }
    }

    private string? OpenScript(Entry entry)
    {
        if (!System.IO.File.Exists(entry.Path))
            return $"O script \"{entry.DisplayName}\" não foi encontrado.";

        var interpreter = DetectInterpreter(System.IO.File.ReadAllText(entry.Path));

        if (entry.RunBackground)
        {
            var proc = Process.Start(NewInfo(interpreter, entry.Path));
            if (proc == null) return "Não foi possível iniciar o script.";
            _processManager.Register(proc, ProcessKind.Script, entry.DisplayName, $"{interpreter} {entry.Path}");
            return null;
        }

        return Start("kitty", "zsh", "-ic", "\"$1\"; exec zsh", "zsh", entry.Path);
    }

    public static string DetectInterpreter(string content)
    {
        var firstLine = content.Split('\n').FirstOrDefault()?.Trim() ?? "";
        if (firstLine.StartsWith("#!"))
        {
            var lower = firstLine.ToLowerInvariant();
            if (lower.Contains("zsh")) return "zsh";
            if (lower.Contains("bash")) return "bash";
            if (lower.EndsWith("sh")) return "sh";
        }
        return "zsh";
    }

    private static ProcessStartInfo NewInfo(string file, params string[] args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = file,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = false
        };
        foreach (var a in args) psi.ArgumentList.Add(a);
        return psi;
    }

    private static string? Start(string file, params string[] args)
    {
        using var p = Process.Start(NewInfo(file, args));
        return p == null ? $"Não foi possível executar {file}." : null;
    }
}
