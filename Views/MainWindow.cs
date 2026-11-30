using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using ShortcutDesktop.Models;
using ShortcutDesktop.Services;
using ShortcutDesktop.ViewModels;

namespace ShortcutDesktop.Views;

public class MainWindow : Window
{
    private readonly MainViewModel _vm;

    // Abas: mantidas em StackPanel renderizado imperativamente (compatível com a
    // API de ItemContainerGenerator desta versão do Avalonia).
    private readonly StackPanel _tabsPanel = new() { Orientation = Orientation.Horizontal };

    // Entradas: vinculadas por data binding ao ItemsSource, evitando recriar
    // controles manualmente a cada mudança.
    private readonly ItemsControl _entriesControl = new();

    private readonly Border _indicator = new()
    {
        Height = 2,
        VerticalAlignment = VerticalAlignment.Top,
        IsVisible = false,
        IsHitTestVisible = false,
        Background = DialogBase.Res("Accent")
    };
    private readonly TextBlock _emptyHint = new()
    {
        Text = "Nenhuma entrada nesta aba.\nUse o botão + ou clique com o botão direito para adicionar.",
        TextAlignment = TextAlignment.Center,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        Foreground = DialogBase.Res("TextDisabled"),
        IsHitTestVisible = false
    };

    private bool _updating;

    // Opacidade definida pelo usuário (restaurada quando a janela está inativa).
    private double _userOpacity;
    private bool _isActive;

    // Estado do arrasto de entrada
    private Entry? _dragEntry;
    private Border? _dragRow;
    private Point _dragStart;
    private bool _dragMoved;
    private int _dragIndex;
    private int _dragTarget;
    private int _dragHoverTab = -1;

    // Estado do arrasto de aba
    private int _tabDrag = -1;
    private double _tabDragStartX;
    private bool _tabDragMoved;
    private int _tabDropIndex = -1;

    public MainWindow(MainViewModel vm)
    {
        _vm = vm;

        Title = Constants.AppName;
        FontFamily = AppFont.Family;
        FontSize = AppFont.Size;
        WindowDecorations = WindowDecorations.None;
        CanResize = true;
        MinWidth = Constants.MinWindowWidth;
        MinHeight = Constants.MinWindowHeight;
        MaxWidth = Constants.MaxWindowWidth;
        MaxHeight = Constants.MaxWindowHeight;
        Width = Math.Min(vm.Config.WindowWidth, Constants.MaxWindowWidth);
        Height = Math.Min(vm.Config.WindowHeight, Constants.MaxWindowHeight);
        Background = DialogBase.Res("WindowBackground");
        ShowInTaskbar = vm.ShowInTaskbar;
        _userOpacity = vm.Config.WindowOpacity;
        Opacity = _isActive ? 1 : _userOpacity;
        Topmost = false;
        WindowStartupLocation = WindowStartupLocation.Manual;
        // Se a posição salva for (0,0) — o que acontece quando o WM reposiciona
        // durante o encerramento — usa o default (100, 100) para não abrir no canto.
        var startX = vm.Config.WindowX > 0 ? vm.Config.WindowX : 100;
        var startY = vm.Config.WindowY > 0 ? vm.Config.WindowY : 100;
        Position = new PixelPoint((int)startX, (int)startY);

        // ---------- Data binding das entradas da aba selecionada ----------
        _entriesControl.ItemsSource = _vm.SelectedTab.Entries;
        _entriesControl.ItemTemplate = new FuncDataTemplate<Entry>((entry, _) => BuildRow(entry));

        // Quando a aba selecionada muda, reativa o ItemsSource das entradas.
        _vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.SelectedTab))
                _entriesControl.ItemsSource = _vm.SelectedTab.Entries;
        };

        Content = BuildLayout();
        KeyDown += OnKeyDown;
        _vm.Changed += Refresh;

        // Opacidade dinâmica: 100% opaca quando ativa (clique ou foco),
        // volta à transparência do usuário quando inativa.
        PointerPressed += (_, _) => { _isActive = true; ApplyDynamicOpacity(); };
        Activated += (_, _) => { _isActive = true; ApplyDynamicOpacity(); };
        Deactivated += (_, _) => { _isActive = false; ApplyDynamicOpacity(); };
        Refresh();
    }

    // ---------- Construção da interface ----------
    private Control BuildLayout()
    {
        var root = new Grid
        {
            RowDefinitions = new RowDefinitions("36,36,*"),
            Background = DialogBase.Res("WindowBackground")
        };

        root.Children.Add(BuildTitleBar());

        var tabBar = new Border
        {
            Background = DialogBase.Res("TitleBarBackground"),
            BorderBrush = DialogBase.Res("EntryBorder"),
            BorderThickness = new Thickness(0, 0, 0, 1),
            Child = new ScrollViewer
            {
                HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Hidden,
                VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
                Content = _tabsPanel
            }
        };
        Grid.SetRow(tabBar, 1);
        root.Children.Add(tabBar);

        var listGrid = new Grid { Background = DialogBase.Res("WindowBackground") };
        listGrid.Children.Add(new ScrollViewer { Content = _entriesControl });
        listGrid.Children.Add(_emptyHint);
        listGrid.Children.Add(_indicator);
        listGrid.ContextMenu = BuildContextMenu();
        Grid.SetRow(listGrid, 2);
        root.Children.Add(listGrid);

        // Grips de redimensionamento nas arestas e cantos sul (janela sem decorações do SO).
        AddResizeGrip(root, WindowEdge.SouthEast, new Thickness(0, 0, 3, 1), HorizontalAlignment.Right, VerticalAlignment.Bottom, StandardCursorType.BottomRightCorner);
        AddResizeGrip(root, WindowEdge.SouthWest, new Thickness(3, 0, 0, 1), HorizontalAlignment.Left, VerticalAlignment.Bottom, StandardCursorType.BottomLeftCorner);
        AddResizeGrip(root, WindowEdge.South, new Thickness(0, 0, 0, 1), HorizontalAlignment.Stretch, VerticalAlignment.Bottom, StandardCursorType.BottomSide);
        AddResizeGrip(root, WindowEdge.East, new Thickness(0, 0, 1, 0), HorizontalAlignment.Right, VerticalAlignment.Stretch, StandardCursorType.RightSide);
        AddResizeGrip(root, WindowEdge.West, new Thickness(1, 0, 0, 0), HorizontalAlignment.Left, VerticalAlignment.Stretch, StandardCursorType.LeftSide);

        return new Border
        {
            BorderBrush = DialogBase.Res("EntryBorder"),
            BorderThickness = new Thickness(1),
            Child = root
        };
    }

    private Control BuildTitleBar()
    {
        var bar = new Border
        {
            Background = DialogBase.Res("TitleBarBackground"),
            Padding = new Thickness(4, 0)
        };
        bar.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && e.Source is not Button)
                BeginMoveDrag(e);
        };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 2,
            VerticalAlignment = VerticalAlignment.Center
        };

        buttons.Children.Add(DialogBase.IconActionButton(
            YamisIcons.FromGeometry(YamisIcons.TabPlusGeometry, DialogBase.Res("Accent"), 14),
            $"Nova aba ({Constants.ShortcutNewTab})", NewTab, width: 28));

        buttons.Children.Add(DialogBase.IconActionButton(
            YamisIcons.FromGeometry(YamisIcons.PlusGeometry, DialogBase.Res("Success"), 14),
            $"Nova entrada ({Constants.ShortcutNewEntry})", NewEntry, width: 28));

        buttons.Children.Add(DialogBase.IconActionButton(
            YamisIcons.LoadYamisIcon("actions/scalable/configure.svg", DialogBase.Res("TextSecondary"), 14),
            $"Configurações ({Constants.ShortcutSettings})", OpenSettings, width: 28));

        buttons.Children.Add(DialogBase.IconActionButton(
            YamisIcons.FromGeometry(YamisIcons.MinimizeGeometry, DialogBase.Res("TextSecondary"), 13),
            "Minimizar", () => WindowState = WindowState.Minimized, width: 28));

        buttons.Children.Add(DialogBase.IconActionButton(
            YamisIcons.FromGeometry(YamisIcons.CloseGeometry, DialogBase.Res("Danger"), 13),
            $"Fechar ({Constants.ShortcutClose})", Close, width: 28));

        var dock = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(buttons, Dock.Right);
        dock.Children.Add(buttons);
        dock.Children.Add(new TextBlock
        {
            Text = Constants.AppName,
            Margin = new Thickness(8, 0, 6, 0),
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeight.Bold,
            FontSize = Constants.FontSmall,
            TextTrimming = TextTrimming.CharacterEllipsis,
            Foreground = DialogBase.Res("TextPrimary"),
            IsHitTestVisible = false
        });
        bar.Child = dock;
        return bar;
    }

    // ---------- Renderização das abas (imperativa, StackPanel) ----------
    private void Refresh()
    {
        if (_updating) return;
        _updating = true;
        try
        {
            RenderTabs();
            // As entradas são renderizadas pelo ItemsControl via data binding;
            // apenas atualizamos o dica de vazio e o indicador se necessário.
            _emptyHint.IsVisible = _vm.SelectedTab.Entries.Count == 0;
        }
        finally
        {
            _updating = false;
        }
    }

    private void RenderTabs()
    {
        _tabsPanel.Children.Clear();
        for (var i = 0; i < _vm.Tabs.Count; i++)
        {
            var index = i;
            var tab = _vm.Tabs[i];
            var selected = i == _vm.SelectedTabIndex;

            var close = DialogBase.IconActionButton(
                YamisIcons.FromGeometry(YamisIcons.CloseGeometry,
                    DialogBase.Res(selected ? "Danger" : "TextDisabled"), 10),
                "Fechar aba",
                () => _ = RemoveTabAsync(tab),
                width: 20, height: 20);
            close.Margin = new Thickness(4, 0, 6, 0);

            var label = new TextBlock
            {
                Text = tab.Name,
                Margin = new Thickness(12, 0, 2, 0),
                FontSize = Constants.FontSmall,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = DialogBase.Res(selected ? "TextPrimary" : "TextSecondary"),
                FontWeight = selected ? FontWeight.Bold : FontWeight.Normal
            };

            var header = new Border
            {
                Tag = index,
                Height = 35,
                Background = selected ? DialogBase.Res("SurfaceBackground") : Brushes.Transparent,
                BorderBrush = selected ? DialogBase.Res("Accent") : Brushes.Transparent,
                BorderThickness = new Thickness(0, 0, 0, 2),
                Cursor = new Cursor(StandardCursorType.Hand),
                Child = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children = { label, close }
                }
            };
            header.PointerPressed += (_, e) => TabPressed(e, index, header);
            header.PointerMoved += (_, e) => TabMoved(e);
            header.PointerReleased += (_, e) => TabReleased(e, index);
            _tabsPanel.Children.Add(header);
        }
    }

    // Linha de uma entrada gerada pelo ItemTemplate do _entriesControl.
    private Control BuildRow(Entry entry)
    {
        var grip = new Border
        {
            Width = 26,
            Background = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.SizeAll),
            Child = new TextBlock
            {
                Text = "⠿",
                FontSize = 13,
                Foreground = DialogBase.Res("TextDisabled"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        ToolTip.SetTip(grip, "Arraste para reordenar ou mover para outra aba");

        var icon = YamisIcons.ForEntry(entry, 15);
        icon.Margin = new Thickness(2, 0, 8, 0);

        var nameText = new TextBlock
        {
            Text = entry.DisplayName,
            FontSize = Constants.FontSmall,
            Foreground = DialogBase.Res("TextPrimary"),
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };

        var hitDock = new DockPanel
        {
            LastChildFill = true,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(icon, Dock.Left);
        hitDock.Children.Add(icon);
        hitDock.Children.Add(nameText);

        var hit = new Border
        {
            Background = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Child = hitDock
        };
        hit.PointerReleased += (_, e) =>
        {
            if (e.InitialPressMouseButton == MouseButton.Left) _ = OpenEntryAsync(entry);
        };

        var edit = DialogBase.IconActionButton(
            YamisIcons.FromGeometry(YamisIcons.EditGeometry, DialogBase.Res("Accent"), 13),
            "Editar", () => _ = EditEntryAsync(entry), width: 26, height: 26);

        var remove = DialogBase.IconActionButton(
            YamisIcons.FromGeometry(YamisIcons.CloseGeometry, DialogBase.Res("Danger"), 13),
            "Remover", () => _ = RemoveEntryAsync(entry), width: 26, height: 26);

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,Auto") };
        Grid.SetColumn(grip, 0);
        Grid.SetColumn(hit, 1);
        Grid.SetColumn(edit, 2);
        Grid.SetColumn(remove, 3);
        grid.Children.Add(grip);
        grid.Children.Add(hit);
        grid.Children.Add(edit);
        grid.Children.Add(remove);

        var card = new Border
        {
            Margin = new Thickness(6, 2),
            Padding = new Thickness(2, 0, 4, 0),
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            Child = grid
        };

        card.PointerEntered += (_, _) =>
        {
            if (_dragEntry == null)
                card.Background = DialogBase.Res("SurfaceBackground");
        };
        card.PointerExited += (_, _) =>
        {
            if (_dragEntry == null)
                card.Background = Brushes.Transparent;
        };

        grip.PointerPressed += (_, e) => EntryDragStart(e, entry, card, grip);
        grip.PointerMoved += (_, e) => EntryDragMove(e);
        grip.PointerReleased += (_, e) => EntryDragEnd(e);

        return new Border { Height = Constants.EntryRowHeight + 2, Child = card };
    }

    private void AddResizeGrip(Grid root, WindowEdge edge, Thickness margin,
        HorizontalAlignment hAlign, VerticalAlignment vAlign, StandardCursorType cursor)
    {
        var size = 10.0;
        var isCorner = edge is WindowEdge.SouthEast or WindowEdge.SouthWest;
        var isHorizontalEdge = edge is WindowEdge.South;
        var isVerticalEdge = edge is WindowEdge.East or WindowEdge.West;

        var grip = new Border
        {
            Width = isHorizontalEdge ? double.NaN : size,
            Height = isVerticalEdge ? double.NaN : size,
            Background = Brushes.Transparent,
            Cursor = new Cursor(cursor),
            Margin = margin,
            HorizontalAlignment = hAlign,
            VerticalAlignment = vAlign
        };
        grip.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                BeginResizeDrag(edge, e);
        };
        Grid.SetRow(grip, 2);
        root.Children.Add(grip);
    }

    private ContextMenu BuildContextMenu()
    {
        MenuItem Item(string header, Action a)
        {
            var m = new MenuItem { Header = header };
            m.Click += (_, _) => a();
            return m;
        }

        return new ContextMenu
        {
            ItemsSource = new object[]
            {
                Item(Constants.MenuNewEntry, NewEntry),
                Item(Constants.MenuNewTab, NewTab),
                Item(Constants.MenuSettings, OpenSettings),
                new Separator(),
                Item(Constants.MenuExit, Close)
            }
        };
    }

    // ---------- Arrastar abas ----------
    private int TabIndexAt(Point p)
    {
        if (p.Y < 0 || p.Y > _tabsPanel.Bounds.Height) return -1;
        for (var i = 0; i < _tabsPanel.Children.Count; i++)
        {
            var b = _tabsPanel.Children[i].Bounds;
            if (p.X >= b.Left && p.X <= b.Right) return i;
        }
        return -1;
    }

    private void HighlightTab(int hover)
    {
        for (var i = 0; i < _tabsPanel.Children.Count; i++)
        {
            if (_tabsPanel.Children[i] is not Border b) continue;
            var selected = i == _vm.SelectedTabIndex;
            b.Background = i == hover && !selected ? DialogBase.Res("SurfaceHover")
                : selected ? DialogBase.Res("SurfaceBackground") : Brushes.Transparent;
            b.BorderBrush = i == hover ? DialogBase.Res("Accent") : selected ? DialogBase.Res("Accent") : Brushes.Transparent;
        }
    }

    private void TabPressed(PointerPressedEventArgs e, int index, Border header)
    {
        if (e.Source is Button || !e.GetCurrentPoint(header).Properties.IsLeftButtonPressed) return;

        if (e.ClickCount >= 2)
        {
            _ = RenameTabAsync(_vm.Tabs[index]);
            e.Handled = true;
            return;
        }

        _tabDrag = index;
        _tabDragStartX = e.GetPosition(_tabsPanel).X;
        _tabDragMoved = false;
        _tabDropIndex = index;
        e.Pointer.Capture(header);
    }

    private void TabMoved(PointerEventArgs e)
    {
        if (_tabDrag < 0) return;
        var p = e.GetPosition(_tabsPanel);
        if (!_tabDragMoved && Math.Abs(p.X - _tabDragStartX) < Constants.DragThreshold) return;

        _tabDragMoved = true;
        var drop = TabIndexAt(new Point(p.X, 1));
        if (drop < 0) drop = p.X < 0 ? 0 : _tabsPanel.Children.Count - 1;
        _tabDropIndex = drop;
        HighlightTab(drop);
    }

    private void TabReleased(PointerReleasedEventArgs e, int index)
    {
        if (_tabDrag < 0) return;
        e.Pointer.Capture(null);
        var from = _tabDrag;
        var moved = _tabDragMoved;
        var drop = _tabDropIndex;
        _tabDrag = -1;
        _tabDragMoved = false;

        if (moved && drop != from)
        {
            _vm.ReorderTabs(from, drop);
        }
        else
        {
            _vm.SelectedTabIndex = index;
            Refresh();
        }
    }

    // ---------- Arrastar entradas ----------
    private void EntryDragStart(PointerPressedEventArgs e, Entry entry, Border card, Control grip)
    {
        if (!e.GetCurrentPoint(grip).Properties.IsLeftButtonPressed) return;
        _dragEntry = entry;
        _dragRow = card;
        _dragIndex = _vm.SelectedTab.Entries.IndexOf(entry);
        _dragTarget = _dragIndex;
        _dragStart = e.GetPosition(_entriesControl);
        _dragMoved = false;
        _dragHoverTab = -1;
        e.Pointer.Capture(grip);
        e.Handled = true;
    }

    private void EntryDragMove(PointerEventArgs e)
    {
        if (_dragEntry == null || _dragRow == null) return;

        var p = e.GetPosition(_entriesControl);
        if (!_dragMoved && Math.Abs(p.Y - _dragStart.Y) < Constants.DragThreshold && Math.Abs(p.X - _dragStart.X) < Constants.DragThreshold)
            return;

        _dragMoved = true;
        _dragRow.Opacity = 0.6;
        _dragRow.Background = DialogBase.Res("SurfaceHover");
        _dragRow.RenderTransform = new TranslateTransform(0, p.Y - _dragStart.Y);
        _dragRow.ZIndex = 10;

        var tabPoint = e.GetPosition(_tabsPanel);
        var hoverTab = TabIndexAt(tabPoint);
        if (hoverTab != _dragHoverTab)
        {
            _dragHoverTab = hoverTab;
            HighlightTab(hoverTab);
        }

        if (hoverTab >= 0)
        {
            _indicator.IsVisible = false;
            return;
        }

        var count = _vm.SelectedTab.Entries.Count;
        _dragTarget = Math.Clamp((int)Math.Floor(p.Y / Constants.EntryRowHeight), 0, count - 1);
        var y = (_dragTarget > _dragIndex ? _dragTarget + 1 : _dragTarget) * Constants.EntryRowHeight - 1;
        _indicator.Margin = new Thickness(8, y, 8, 0);
        _indicator.IsVisible = true;
    }

    private void EntryDragEnd(PointerReleasedEventArgs e)
    {
        if (_dragEntry == null) return;
        e.Pointer.Capture(null);

        var entry = _dragEntry;
        var moved = _dragMoved;
        var hoverTab = _dragHoverTab;
        var target = _dragTarget;
        var from = _dragIndex;
        _dragEntry = null;
        _dragRow = null;
        _dragMoved = false;
        _dragHoverTab = -1;
        _indicator.IsVisible = false;

        if (!moved)
        {
            Refresh();
            return;
        }

        if (hoverTab >= 0 && hoverTab != _vm.SelectedTabIndex)
            _vm.MoveEntryToTab(entry, _vm.SelectedTab, _vm.Tabs[hoverTab]);
        else if (target != from)
            _vm.MoveEntry(_vm.SelectedTab, from, target);
        else
            Refresh();
    }

    // ---------- Abas: selecionar, renomear, reordenar ----------
    private async Task NewTabAsync()
    {
        var name = await TextInputDialog.Show("Nome da nova aba:", "Nova aba", "Nova aba");
        if (!string.IsNullOrWhiteSpace(name)) _vm.AddTab(name.Trim());
    }

    private async Task RenameTabAsync(Tab tab)
    {
        var name = await TextInputDialog.Show("Novo nome da aba:", "Renomear aba", tab.Name);
        if (!string.IsNullOrWhiteSpace(name)) _vm.RenameTab(tab, name);
    }

    private async Task RemoveTabAsync(Tab tab)
    {
        if (_vm.Tabs.Count <= 1)
        {
            await MessageDialog.Show(Constants.MsgMustKeepOneTab, "Aviso");
            return;
        }
        if (await ConfirmDialog.Show(string.Format(Constants.MsgTabRemoved, tab.Name)) == true)
            _vm.RemoveTab(tab);
    }

    // ---------- Ações ----------
    private async Task OpenEntryAsync(Entry entry)
    {
        var message = _vm.Open(entry);
        if (message != null) await MessageDialog.Show(message, "Aviso");

        Show();
        Activate();
        if (WindowState == Avalonia.Controls.WindowState.Minimized)
            WindowState = Avalonia.Controls.WindowState.Normal;
    }

    private void NewTab() => _ = NewTabAsync();

    private void NewEntry() => _ = NewEntryAsync();

    private async Task NewEntryAsync()
    {
        var result = await NewEntryDialog.Show(null);
        if (result != null) _vm.AddEntry(result);
    }

    private async Task EditEntryAsync(Entry entry)
    {
        var result = await NewEntryDialog.Show(entry);
        if (result != null) _vm.UpdateEntry(entry, result);
    }

    private async Task RemoveEntryAsync(Entry entry)
    {
        if (await ConfirmDialog.Show(string.Format(Constants.MsgEntryRemoved, entry.DisplayName)) == true)
            _vm.RemoveEntry(entry);
    }

    private void OpenSettings()
    {
        var dlg = new SettingsDialog(_vm, ApplyWindowSettings);
        _ = dlg.ShowDialog(this);
    }

    private void OpenProcesses()
    {
        var dlg = new ProcessManagerWindow(_vm);
        _ = dlg.ShowDialog(this);
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
        switch (e.Key)
        {
            case Key.N: NewEntry(); break;
            case Key.T: NewTab(); break;
            case Key.OemComma: OpenSettings(); break;
            case Key.Q: Close(); break;
            default: return;
        }
        e.Handled = true;
    }

    // ---------- Janela ----------
    public void ApplyWindowSettings()
    {
        ShowInTaskbar = _vm.ShowInTaskbar;
        _userOpacity = _vm.WindowOpacity;
        ApplyDynamicOpacity();
        if (TryGetPlatformHandle() is { } h && h.HandleDescriptor == "XID")
            SystemIntegration.SetKeepBelow(h.Handle, _vm.KeepBelow);
    }

    private void ApplyDynamicOpacity()
    {
        Opacity = _isActive ? 1 : _userOpacity;
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        _vm.RemoveInvalid();
        ApplyWindowSettings();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // Não grava posição (0,0): o WM reposiciona a janela para lá durante o
        // encerramento, sobrescrevendo a posição correta. Só salva quando a
        // posição for válida (diferente da origem da tela).
        if (WindowState != Avalonia.Controls.WindowState.Minimized
            && Position.X > 0 && Position.Y > 0)
        {
            _vm.SaveWindowState(Position.X, Position.Y, Width, Height);
        }

        _vm.Shutdown();
        _vm.Dispose();
        base.OnClosing(e);
    }
}
