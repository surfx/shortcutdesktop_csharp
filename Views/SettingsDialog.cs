using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using ShortcutDesktop.Services;
using ShortcutDesktop.ViewModels;
using static ShortcutDesktop.Services.Constants;

namespace ShortcutDesktop.Views;

public class SettingsDialog : DialogBase
{
    private readonly MainViewModel _vm;
    private readonly Action _applyWindow;
    private readonly ListBox _tabList = new()
    {
        Height = 130,
        Background = Brushes.Transparent
    };

    public SettingsDialog(MainViewModel vm, Action applyWindow)
    {
        _vm = vm;
        _applyWindow = applyWindow;
        Width = 520;
        Height = 560;

        var panel = new StackPanel { Spacing = 4, Margin = new Thickness(16, 0, 16, 16) };

        panel.Children.Add(Section(SettingsSectionSystem));
        panel.Children.Add(Option(SettingsOptAutostart,
            _vm.StartWithSystem, v => _vm.StartWithSystem = v));
        panel.Children.Add(Option(SettingsOptTaskbar,
            _vm.ShowInTaskbar, v => { _vm.ShowInTaskbar = v; _applyWindow(); }));

        panel.Children.Add(Section(SettingsSectionWindow));
        panel.Children.Add(Option(SettingsOptKeepBelow,
            _vm.KeepBelow, v => { _vm.KeepBelow = v; _applyWindow(); }));
        panel.Children.Add(Option(SettingsOptKillProcesses,
            _vm.KillProcessesOnExit, v => _vm.KillProcessesOnExit = v));

        // Slider de transparência da janela.
        var opacityValue = new TextBlock
        {
            Text = $"{(_vm.WindowOpacity * 100):F0}%",
            FontSize = Constants.FontTiny,
            Foreground = Res("TextSecondary"),
            Margin = new Thickness(4, 0, 0, 0),
            MinWidth = 30
        };
        var opacitySlider = new Slider
        {
            Minimum = Constants.OpacityMin,
            Maximum = Constants.OpacityMax,
            Value = _vm.WindowOpacity,
            TickFrequency = Constants.OpacityStep,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        opacitySlider.ValueChanged += (_, e) =>
        {
            _vm.WindowOpacity = opacitySlider.Value;
            opacityValue.Text = $"{(opacitySlider.Value * 100):F0}%";
            _applyWindow();
        };
        var sliderRow = new StackPanel
        {
            Spacing = 4,
            Margin = new Thickness(0, 4, 0, 0)
        };

        var dock = new DockPanel { LastChildFill = true };
        var opacityLabel = new TextBlock
        {
            Text = "Transp.:",
            Foreground = Res("TextPrimary"),
            FontSize = Constants.FontTiny,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(opacityLabel, Dock.Left);
        dock.Children.Add(opacityLabel);

        DockPanel.SetDock(opacityValue, Dock.Right);
        dock.Children.Add(opacityValue);
        dock.Children.Add(opacitySlider);

        sliderRow.Children.Add(dock);

        panel.Children.Add(sliderRow);

        panel.Children.Add(Section(SettingsSectionTabs));
        panel.Children.Add(_tabList);
        var add = new Button { Content = SettingsBtnAdd };
        add.Click += async (_, _) =>
        {
            var name = await TextInputDialog.Show("Nome da nova aba:", SettingsTabNamePlaceholder, SettingsTabNamePlaceholder);
            if (!string.IsNullOrWhiteSpace(name)) { _vm.AddTab(name.Trim()); FillTabs(); }
        };
        var rename = new Button { Content = SettingsBtnRename };
        rename.Click += async (_, _) =>
        {
            var i = _tabList.SelectedIndex;
            if (i < 0) return;
            var name = await TextInputDialog.Show("Novo nome da aba:", "Renomear aba", _vm.Tabs[i].Name);
            if (!string.IsNullOrWhiteSpace(name)) { _vm.RenameTab(_vm.Tabs[i], name); FillTabs(); }
        };
        var remove = new Button { Content = SettingsBtnRemove };
        remove.Click += async (_, _) =>
        {
            var i = _tabList.SelectedIndex;
            if (i < 0) return;
            if (_vm.Tabs.Count <= 1)
            {
                await MessageDialog.Show(Constants.MsgMustKeepOneTab, "Aviso");
                return;
            }
            if (await ConfirmDialog.Show(string.Format(Constants.MsgTabRemoved, _vm.Tabs[i].Name)) == true)
            {
                _vm.RemoveTab(_vm.Tabs[i]);
                FillTabs();
            }
        };
        var export = DialogBase.ActionButton("💾", "Exportar configuração", async () => await OnExport(), accent: true, width: 32);
        var import = DialogBase.ActionButton("📂", "Importar configuração", async () => await OnImport(), width: 32);
        var close = DialogBase.ActionButton(SettingsBtnClose, null, Close, danger: true);

        var bottomLeft = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Children = { add, rename, remove }
        };
        var bottomRight = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Children = { export, import, close }
        };
        DockPanel.SetDock(bottomLeft, Dock.Left);
        DockPanel.SetDock(bottomRight, Dock.Right);

        var bottom = new Border
        {
            Background = Res("TitleBarBackground"),
            Padding = new Thickness(8),
            Child = new DockPanel
            {
                LastChildFill = false,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Children = { bottomLeft, bottomRight }
            }
        };

        var root = new Grid { RowDefinitions = new RowDefinitions("36,*,Auto") };
        root.Children.Add(CreateTitleBar("Configurações"));
        var scroll = new ScrollViewer { Content = panel };
        Grid.SetRow(scroll, 1);
        Grid.SetRow(bottom, 2);
        root.Children.Add(scroll);
        root.Children.Add(bottom);
        Content = Frame(root);

        FillTabs();
    }

    private async Task OnExport()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Exportar configuração",
            SuggestedFileName = "shortcutdesktop-export.json"
        });
        if (file != null) _vm.ConfigService.Export(file.Path.LocalPath);
    }

    private async Task OnImport()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Importar configuração",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("JSON") { Patterns = ["*.json"] }
            ]
        });
        if (files != null && files.Count > 0 && _vm.ConfigService.Import(files[0].Path.LocalPath))
        {
            _vm.SaveNow();
            _vm.NotifyChanged();
            FillTabs();
        }
    }

    private void FillTabs()
    {
        _tabList.ItemsSource = _vm.Tabs.Select(t => t.Name).ToList();
    }

    private static TextBlock Section(string text) => new()
    {
        Text = text,
        FontSize = Constants.FontTiny,
        FontWeight = FontWeight.Bold,
        Foreground = Res("Accent"),
        Margin = new Thickness(0, 10, 0, 2)
    };

    private static Control Option(string title, bool value, Action<bool> set)
    {
        var cb = new CheckBox
        {
            Content = title, IsChecked = value,
            Foreground = Res("TextPrimary"), FontSize = Constants.FontTiny
        };
        cb.IsCheckedChanged += (_, _) => set(cb.IsChecked == true);
        return new StackPanel { Children = { cb } };
    }
}
