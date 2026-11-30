using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using ShortcutDesktop.Models;
using ShortcutDesktop.Services;

namespace ShortcutDesktop.Views;

public class NewEntryDialog : DialogBase
{
    private readonly Entry? _editing;
    private readonly TabControl _tabs = new()
    {
        FontSize = Constants.FontTiny
    };
    private readonly TextBox _pathText = Input();
    private readonly TextBox _nameText = Input();
    private readonly TextBox _scriptNameText = Input();
    private readonly TextBox _scriptContentText = Input();
    private readonly CheckBox _backgroundCheck = new()
    {
        Content = "Executar em background (sem terminal)",
        Foreground = Res("TextPrimary"),
        FontSize = Constants.FontTiny
    };
    private readonly TextBlock _error = new() { Foreground = Res("Danger"), FontSize = Constants.FontTiny };

    public Entry? Result { get; private set; }

    private NewEntryDialog(Entry? editing)
    {
        _editing = editing;
        Width = Constants.DialogNewEntryEditWidth;
        SizeToContent = SizeToContent.Height;

        _pathText.IsReadOnly = true;
        _pathText.PlaceholderText = "Selecione uma pasta ou arquivo";
        _scriptContentText.AcceptsReturn = true;
        _scriptContentText.Height = 120;
        _scriptContentText.FontFamily = new FontFamily("Inter, sans-serif");
        _scriptContentText.Text = Constants.DefaultScript;

        var title = editing == null ? Constants.NewEntryTitleNew : Constants.NewEntryTitleEdit;

        _tabs.Items.Add(new TabItem { Header = Constants.NewEntryTabSelection, Content = BuildSelectionTab(), FontSize = Constants.FontTiny });
        _tabs.Items.Add(new TabItem { Header = Constants.NewEntryTabScript, Content = BuildScriptTab(), FontSize = Constants.FontTiny });

        var body = new StackPanel
        {
            Spacing = 4,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Top
        };
        _error.Height = 0;
        _error.MinHeight = 0;
        body.Children.Add(_error);
        body.Children.Add(_tabs);

        _tabs.HorizontalAlignment = HorizontalAlignment.Stretch;

        var cancelBtn = DialogBase.ActionButton(Constants.BtnCancel, null, Close);
        cancelBtn.Width = 60;
        var saveBtn = DialogBase.ActionButton(Constants.BtnSave, null, Save, accent: true);
        saveBtn.Width = 60;

        this.Content = BuildStandardDialog(title, body, cancelBtn, saveBtn);

        if (editing != null) Load(editing);
    }

    private static TextBox Input() => new()
    {
        Foreground = Res("TextPrimary"),
        Background = Res("TitleBarBackground"),
        BorderBrush = Res("EntryBorder"),
        FontSize = Constants.FontBody
    };

    private Control BuildSelectionTab()
    {
        var folderBtn = IconBtn("📂");
        folderBtn.Click += async (_, _) => await PickFolder();
        var fileBtn = IconBtn("📄");
        fileBtn.Click += async (_, _) => await PickFile();

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        buttons.Children.Add(folderBtn);
        buttons.Children.Add(fileBtn);

        var row = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(buttons, Dock.Right);
        buttons.Margin = new Thickness(6, 0, 0, 0);
        row.Children.Add(buttons);
        row.Children.Add(_pathText);

        var panel = new StackPanel { Spacing = 8, Margin = new Thickness(0, 12, 0, 0) };
        panel.Children.Add(Label("Caminho da pasta ou arquivo:"));
        panel.Children.Add(row);
        panel.Children.Add(Label("Nome da entrada:"));
        panel.Children.Add(_nameText);
        return panel;
    }

    private Control BuildScriptTab()
    {
        var panel = new StackPanel { Spacing = 8, Margin = new Thickness(0, 12, 0, 0) };
        panel.Children.Add(Label("Nome do script:"));
        panel.Children.Add(_scriptNameText);
        panel.Children.Add(Label("Conteúdo do script:"));
        panel.Children.Add(_scriptContentText);
        panel.Children.Add(_backgroundCheck);
        return panel;
    }


    private static Button IconBtn(string icon) => new()
    {
        Content = icon,
        Width = 36,
        Height = 34,
        Padding = new Thickness(0),
        HorizontalContentAlignment = HorizontalAlignment.Center,
        VerticalContentAlignment = VerticalAlignment.Center,
        Background = Res("TitleBarBackground"),
        BorderBrush = Res("EntryBorder"),
        BorderThickness = new Thickness(1),
        Foreground = Res("TextPrimary"),
        FontSize = Constants.FontBody
    };

    private void Load(Entry e)
    {
        if (e.Type == EntryType.Script)
        {
            _tabs.SelectedIndex = 1;
            _scriptNameText.Text = e.Name;
            _scriptContentText.Text = e.Content;
            _backgroundCheck.IsChecked = e.RunBackground;
        }
        else
        {
            _pathText.Text = e.Path;
            _nameText.Text = e.Name;
        }
    }

    private async Task PickFolder()
    {
        var result = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Selecionar pasta",
            AllowMultiple = false
        });
        if (result.Count > 0) SetPath(result[0].Path.LocalPath);
    }

    private async Task PickFile()
    {
        var result = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Selecionar arquivo",
            AllowMultiple = false
        });
        if (result.Count > 0) SetPath(result[0].Path.LocalPath);
    }

    private void SetPath(string path)
    {
        _pathText.Text = path;
        if (string.IsNullOrWhiteSpace(_nameText.Text))
            _nameText.Text = System.IO.Path.GetFileName(path.TrimEnd('/'));
    }

    public static EntryType Classify(string path)
    {
        if (Directory.Exists(path)) return EntryType.Folder;
        var ext = System.IO.Path.GetExtension(path).ToLowerInvariant();
        if (Constants.AudioExtensions.Contains(ext)) return EntryType.AudioFile;
        if (Constants.ScriptExtensions.Contains(ext)) return EntryType.ScriptExternal;
        return IsText(path) ? EntryType.TextFile : EntryType.Other;
    }

    private static bool IsText(string path)
    {
        try
        {
            using var fs = File.OpenRead(path);
            var buf = new byte[4096];
            var n = fs.Read(buf, 0, buf.Length);
            return !buf.Take(n).Contains((byte)0);
        }
        catch
        {
            return false;
        }
    }

    private void Save()
    {
        _error.Text = "";
        _error.Height = 0;
        var entry = new Entry { Id = _editing?.Id ?? Guid.NewGuid().ToString("N")[..8] };

        if (_tabs.SelectedIndex == 0)
        {
            var path = _pathText.Text ?? "";
            if (string.IsNullOrWhiteSpace(path) || !(File.Exists(path) || Directory.Exists(path)))
            {
                _error.Text = "Selecione uma pasta ou arquivo existente.";
                _error.Height = double.NaN;
                return;
            }
            var name = _nameText.Text?.Trim() ?? "";
            entry.Path = path;
            entry.Name = name.Length > 0 ? name : System.IO.Path.GetFileName(path.TrimEnd('/'));
            entry.Type = Classify(path);
        }
        else
        {
            var name = _scriptNameText.Text?.Trim() ?? "";
            var content = _scriptContentText.Text ?? "";
            if (name.Length == 0 || string.IsNullOrWhiteSpace(content))
            {
                _error.Text = "Informe o nome e o conteúdo do script.";
                _error.Height = double.NaN;
                return;
            }
            entry.Name = name;
            entry.Content = content;
            entry.Type = EntryType.Script;
            entry.RunBackground = _backgroundCheck.IsChecked == true;
        }

        Result = entry;
        Close();
    }

    public static async Task<Entry?> Show(Entry? editEntry)
    {
        var dlg = new NewEntryDialog(editEntry);
        await dlg.ShowDialog(TopWindow());
        return dlg.Result;
    }
}
