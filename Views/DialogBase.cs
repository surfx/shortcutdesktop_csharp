using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using ShortcutDesktop.Services;

namespace ShortcutDesktop.Views;

public static class AppFont
{
    // Mesma família do prompt do zsh (powerlevel10k).
    public static readonly FontFamily Family = new("Inter, sans-serif");
    public const double Size = 10;
}

public abstract class DialogBase : Window
{
    protected DialogBase()
    {
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        WindowDecorations = WindowDecorations.None;
        CanResize = false;
        ShowInTaskbar = false;
        Background = Res("WindowBackground");
        FontFamily = AppFont.Family;
        FontSize = AppFont.Size;
    }

    // Janela mais recente: diálogos abertos a partir de outros diálogos usam este como dono.
    protected static Window TopWindow()
    {
        if (Application.Current?.ApplicationLifetime is not
            Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime lt)
        {
            throw new InvalidOperationException(
                "ApplicationLifetime não é IClassicDesktopStyleApplicationLifetime.");
        }
        return lt.Windows.Last();
    }

    public static IBrush Res(string key) => (IBrush)Application.Current!.Resources[key]!;

    protected void MoveFromTitleBar(PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && e.Source is not Button)
            BeginMoveDrag(e);
    }

    protected Border CreateTitleBar(string title, Action? onClose = null)
    {
        var close = new Button
        {
            Content = "✕", Width = 32, Height = 28,
            Background = Brushes.Transparent, BorderThickness = new Thickness(0),
            Foreground = Res("Danger")
        };
        close.Click += (_, _) => (onClose ?? Close)();

        var dock = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(close, Dock.Right);
        dock.Children.Add(close);
        dock.Children.Add(new TextBlock
        {
            Text = title,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0),
            Foreground = Res("TextPrimary"),
            FontSize = Constants.FontTiny,
            FontWeight = FontWeight.Bold
        });

        var bar = new Border { Background = Res("TitleBarBackground"), Child = dock };
        bar.PointerPressed += (_, e) => MoveFromTitleBar(e);
        return bar;
    }

    protected static TextBlock Label(string text) => new()
    {
        Text = text,
        FontSize = Constants.FontTiny,
        Foreground = Res("TextSecondary"),
        Margin = new Thickness(0, 4, 0, 0)
    };

    protected static Control Frame(Control child) => new Border
    {
        BorderBrush = Res("EntryBorder"),
        BorderThickness = new Thickness(1),
        Child = child
    };

    // Constrói o esqueleto padrão de um diálogo: barra de título (reaproveitando
    // CreateTitleBar), conteúdo e painel de botões alinhado à direita inferior.
    // Cada subclasse passa apenas o título, o conteúdo específico e os botões
    // que deseja exibir.
    protected Control BuildStandardDialog(string title, Control content, params Button[] buttons)
    {
        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition(new GridLength(32, GridUnitType.Pixel)));
        root.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Star)));

        var titleBar = CreateTitleBar(title);

        var contentBorder = new Border
        {
            Padding = new Thickness(16, 0, 16, 16),
            Child = new Grid
            {
                RowDefinitions = new RowDefinitions("*, Auto"),
                VerticalAlignment = VerticalAlignment.Top
            }
        };
        var contentPanel = (Grid)contentBorder.Child!;

        contentPanel.Children.Add(content);
        Grid.SetRow(content, 0);

        if (buttons.Length > 0)
        {
            var btnPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 8
            };
            foreach (var b in buttons) btnPanel.Children.Add(b);
            contentPanel.Children.Add(btnPanel);
            Grid.SetRow(btnPanel, 1);
        }

        root.Children.Add(titleBar);
        root.Children.Add(contentBorder);
        Grid.SetRow(titleBar, 0);
        Grid.SetRow(contentBorder, 1);

        return root;
    }

    // Constrói o conteúdo padrão de um diálogo simples: um Grid com o conteúdo
    // na linha superior (star) e um painel de botões alinhado à direita na
    // linha inferior (Auto). Reduz duplicação entre MessageDialog,
    // ConfirmDialog e TextInputDialog.
    protected Control BuildContentDialog(Control content, params Button[] buttons)
    {
        var btnPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8,
            Margin = new Thickness(0, 8, 0, 0)
        };
        foreach (var b in buttons) btnPanel.Children.Add(b);

        var contentPanel = new Grid
        {
            RowDefinitions = new RowDefinitions("*, Auto"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Top
        };
        contentPanel.Children.Add(content);
        Grid.SetRow(content, 0);
        contentPanel.Children.Add(btnPanel);
        Grid.SetRow(btnPanel, 1);

        return BuildStandardDialog(Title ?? "", contentPanel);
    }

    // Botão de ação padrão (ícone ou texto curto), usado pelos diálogos e pela
    // janela principal. Centraliza a aparência: fundo transparente, sem borda,
    // tamanho fixo e cor de acordo com o estilo (danger / accent / success /
    // primary).
    public static Button ActionButton(string content, string? tip, Action click,
        bool danger = false, bool accent = false, bool success = false, double? width = null,
        double? fontSize = null)
    {
        var b = new Button
        {
            Content = content,
            FontFamily = new FontFamily("Inter, sans-serif"),
            Width = width ?? (content.Length > 1 ? 44 : 36),
            Height = 28,
            Padding = new Thickness(0),
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Foreground = Res(success ? "Success" : accent ? "Accent" : danger ? "Danger" : "TextPrimary"),
            FontSize = fontSize ?? AppFont.Size
        };
        if (tip != null) ToolTip.SetTip(b, tip);
        b.Click += (_, _) => click();
        return b;
    }

    public static Button IconActionButton(Control icon, string? tip, Action click,
        double width = 30, double height = 28)
    {
        var b = new Button
        {
            Content = icon,
            Width = width,
            Height = height,
            Padding = new Thickness(0),
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        if (tip != null) ToolTip.SetTip(b, tip);
        b.Click += (_, _) => click();
        return b;
    }

}
