using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using ShortcutDesktop.Models;

namespace ShortcutDesktop.Services;

public interface IConfigService
{
    AppConfig Config { get; }
    string ConfigPath { get; }
    string ScriptsDir { get; }
    void Load();
    void Save();
    void Export(string path);
    bool Import(string path);
    string SaveScript(Entry entry);
}

public class ConfigService : IConfigService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public AppConfig Config { get; private set; } = new();
    public string ConfigPath { get; }
    public string ScriptsDir { get; }

    public ConfigService()
    {
        var baseDir = ResolveBaseDir();
        ConfigPath = System.IO.Path.Combine(baseDir, Constants.ConfigFileName);
        ScriptsDir = System.IO.Path.Combine(baseDir, Constants.ScriptsFolderName);
    }

    // Preferência: dados ao lado do executável; se não houver permissão de
    // escrita, usa a pasta de configuração do usuário (especificação, seção 13).
    private static string ResolveBaseDir()
    {
        var exeDir = AppContext.BaseDirectory;
        if (CanWrite(exeDir)) return exeDir;

        var xdg = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        var root = string.IsNullOrEmpty(xdg)
            ? System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config")
            : xdg;
        var dir = System.IO.Path.Combine(root, "shortcutdesktop");
        System.IO.Directory.CreateDirectory(dir);
        return dir;
    }

    private static bool CanWrite(string dir)
    {
        try
        {
            var probe = System.IO.Path.Combine(dir, ".write-test-" + Environment.ProcessId);
            System.IO.File.WriteAllText(probe, "");
            System.IO.File.Delete(probe);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Load()
    {
        try
        {
            if (System.IO.File.Exists(ConfigPath))
            {
                var loaded = JsonSerializer.Deserialize<AppConfig>(System.IO.File.ReadAllText(ConfigPath), JsonOptions);
                if (loaded != null)
                {
                    loaded.WindowWidth = Math.Max(Constants.MinWindowWidth, loaded.WindowWidth);
                    loaded.WindowHeight = Math.Max(Constants.MinWindowHeight, loaded.WindowHeight);
                    loaded.Tabs ??= new ObservableCollection<Tab>();
                    foreach (var t in loaded.Tabs) t.Entries ??= new ObservableCollection<Entry>();
                    Config = loaded;
                }
            }
        }
        catch (Exception ex)
        {
            // Arquivo corrompido: preserva o ruim e segue com a configuração inicial.
            Console.WriteLine($"Falha ao carregar configurações: {ex.Message}");
            try
            {
                System.IO.File.Move(ConfigPath, ConfigPath + ".corrompido-" + DateTime.Now.Ticks);
            }
            catch { }
            Config = new AppConfig();
        }

        if (Config.Tabs.Count == 0)
            Config.Tabs.Add(new Tab { Name = "Geral" });
        Config.SelectedTabIndex = Math.Clamp(Config.SelectedTabIndex, 0, Config.Tabs.Count - 1);
    }

    public void Save()
    {
        try
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ConfigPath)!);

            var tmp = ConfigPath + ".tmp";
            System.IO.File.WriteAllText(tmp, JsonSerializer.Serialize(Config, JsonOptions));

            // Cópia de segurança da versão anterior antes de confirmar a nova.
            if (System.IO.File.Exists(ConfigPath))
                System.IO.File.Copy(ConfigPath, ConfigPath + Constants.BackupExtension, overwrite: true);

            System.IO.File.Move(tmp, ConfigPath, overwrite: true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao salvar configurações: {ex.Message}");
        }
    }

    // Exporta toda a configuração (abas, entradas, scripts, janela, preferências)
    // para um arquivo JSON no caminho informado.
    public void Export(string path)
    {
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        var tmp = path + ".tmp";
        System.IO.File.WriteAllText(tmp, JsonSerializer.Serialize(Config, JsonOptions));
        System.IO.File.Move(tmp, path, overwrite: true);
    }

    // Importa configuração de um arquivo JSON, substituindo a atual e salvando-a
    // no local padrão. Retorna true se conseguiu carregar.
    public bool Import(string path)
    {
        try
        {
            var loaded = JsonSerializer.Deserialize<AppConfig>(System.IO.File.ReadAllText(path), JsonOptions);
            if (loaded == null) return false;

            loaded.WindowWidth = Math.Max(Constants.MinWindowWidth, loaded.WindowWidth);
            loaded.WindowHeight = Math.Max(Constants.MinWindowHeight, loaded.WindowHeight);
            loaded.Tabs ??= new ObservableCollection<Tab>();
            foreach (var t in loaded.Tabs) t.Entries ??= new ObservableCollection<Entry>();
            Config = loaded;

            Save();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao importar configurações: {ex.Message}");
            return false;
        }
    }

    public string SaveScript(Entry entry)
    {
        System.IO.Directory.CreateDirectory(ScriptsDir);
        var path = System.IO.Path.Combine(ScriptsDir, entry.Id + ".sh");
        System.IO.File.WriteAllText(path, entry.Content.Replace("\r\n", "\n"));
        if (!OperatingSystem.IsWindows())
        {
            System.IO.File.SetUnixFileMode(path,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
                UnixFileMode.GroupRead | UnixFileMode.OtherRead);
        }
        entry.Path = path;
        return path;
    }
}
