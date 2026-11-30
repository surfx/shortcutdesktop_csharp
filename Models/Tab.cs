using System.Collections.ObjectModel;

namespace ShortcutDesktop.Models;

public class Tab : ObservableObject
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];

    private string _name = "Nova aba";
    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    public ObservableCollection<Entry> Entries { get; set; } = new();
}
