using System.ComponentModel;

namespace ShortcutDesktop.Models;

public class Entry : ObservableObject
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];

    private string _name = "";
    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    private string _path = "";
    public string Path
    {
        get => _path;
        set => Set(ref _path, value);
    }

    private string _content = "";
    public string Content
    {
        get => _content;
        set => Set(ref _content, value);
    }

    private bool _runBackground;
    public bool RunBackground
    {
        get => _runBackground;
        set => Set(ref _runBackground, value);
    }

    private EntryType _type = EntryType.Other;
    public EntryType Type
    {
        get => _type;
        set => Set(ref _type, value);
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsScript => Type == EntryType.Script || Type == EntryType.ScriptExternal;

    [System.Text.Json.Serialization.JsonIgnore]
    public string DisplayName =>
        string.IsNullOrWhiteSpace(Name)
            ? (Path.Length > 0 ? System.IO.Path.GetFileName(Path) : "Entrada")
            : Name;
}
