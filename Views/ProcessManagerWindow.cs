using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using ShortcutDesktop.Services;
using ShortcutDesktop.ViewModels;

namespace ShortcutDesktop.Views;

public class ProcessManagerWindow : DialogBase
{
    public ProcessManagerWindow(MainViewModel vm)
    {
        DataContext = vm;
        Title = Constants.PmTitle;
        Width = Constants.DialogProcessManagerWidth;
        Height = Constants.DialogProcessManagerHeight;

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition(new GridLength(32, GridUnitType.Pixel)));
        root.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Star)));
        root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        var titleBar = CreateTitleBar("Gerenciador");
        titleBar.PointerPressed += (s, e) => MoveFromTitleBar(e);

        var content = new Border { Padding = new Thickness(16) };
        var contentPanel = new DockPanel { LastChildFill = true };

        var hint = new TextBlock
        {
            Text = Constants.PmHint,
            Foreground = Res("TextSecondary"),
            FontSize = Constants.FontTiny, Margin = new Thickness(0, 0, 0, 8)
        };

        var list = new ListBox
        {
            Name = "ProcessList",
            Background = Res("WindowBackground"),
            BorderBrush = Res("EntryBorder"),
            Foreground = Res("TextPrimary"),
            SelectionMode = SelectionMode.Single
        };
        list.ItemsSource = vm.Processes;
        list.ItemTemplate = new FuncDataTemplate<ShortcutDesktop.Models.ProcessInfo>((proc, scope) =>
        {
            var border = new Border
            {
                Background = Res("SurfaceBackground"),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(8), MinHeight = 48,
                Margin = new Thickness(0, 0, 0, 6)
            };
            var dock = new DockPanel { LastChildFill = true };
            var state = new TextBlock
            {
                Foreground = Res("TextSecondary"),
                FontSize = Constants.FontTiny
            };
            state.Bind(TextBlock.TextProperty, new Binding("State"));
            var stack = new StackPanel();
            var name = new TextBlock
            {
                FontWeight = FontWeight.Bold,
                Foreground = Res("TextPrimary")
            };
            name.Bind(TextBlock.TextProperty, new Binding("Name"));
            var cmd = new TextBlock
            {
                Foreground = Res("TextSecondary"),
                FontSize = Constants.FontTiny,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            cmd.Bind(TextBlock.TextProperty, new Binding("Command"));
            var started = new TextBlock
            {
                Foreground = Res("TextDisabled"),
                FontSize = Constants.FontTiny
            };
            started.Bind(TextBlock.TextProperty, new Binding("StartedAt") { StringFormat = "iniciado em {0:HH:mm:ss}" });
            stack.Children.Add(name);
            stack.Children.Add(cmd);
            stack.Children.Add(started);
            dock.Children.Add(state);
            dock.Children.Add(stack);
            DockPanel.SetDock(state, Dock.Right);
            border.Child = dock;
            return border;
        });

        DockPanel.SetDock(hint, Dock.Top);
        contentPanel.Children.Add(hint);
        contentPanel.Children.Add(list);
        content.Child = contentPanel;

        var bottom = new Border
        {
            Background = Res("TitleBarBackground"),
            Padding = new Thickness(8), MinHeight = 48,
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 8
            }
        };
        var bottomPanel = (StackPanel)bottom.Child!;
        var killSel = DialogBase.ActionButton(Constants.PmKillSelected, null, () =>
        {
            if (list.SelectedItem is ShortcutDesktop.Models.ProcessInfo info)
                vm.KillProcess(info);
        });
        killSel.Width = 140;
        var killAll = DialogBase.ActionButton(Constants.PmKillAll, null, vm.KillAllProcesses, danger: true);
        killAll.Width = 110;
        var fechar = DialogBase.ActionButton(Constants.PmClose, null, Close);
        fechar.Width = 55;
        bottomPanel.Children.Add(killSel);
        bottomPanel.Children.Add(killAll);
        bottomPanel.Children.Add(fechar);

        root.Children.Add(titleBar);
        root.Children.Add(content);
        root.Children.Add(bottom);
        Grid.SetRow(titleBar, 0);
        Grid.SetRow(content, 1);
        Grid.SetRow(bottom, 2);

        this.Content = root;
    }
}
