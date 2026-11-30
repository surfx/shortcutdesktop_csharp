using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using ShortcutDesktop.Services;
using Avalonia.Threading;

namespace ShortcutDesktop.Views;

public class TextInputDialog : DialogBase
{
    private readonly TextBlock _promptText;
    private readonly TextBox _inputText;
    private readonly TextBlock _error;
    public string? Result { get; private set; }

    public TextInputDialog()
    {
        Title = "Nova aba";
        Width = Constants.DialogTextInputWidth;
        SizeToContent = SizeToContent.Height;

        _promptText = new TextBlock
        {
            Foreground = Res("TextPrimary"),
            FontSize = Constants.FontTiny
        };

        _error = new TextBlock
        {
            Foreground = Res("Danger"),
            FontSize = Constants.FontTiny,
            IsVisible = false,
            Margin = new Thickness(0, 4, 0, 0)
        };

        _inputText = new TextBox
        {
            Height = 34,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Foreground = Res("TextPrimary"),
            Background = Res("WindowBackground"),
            BorderBrush = Res("EntryBorder"),
            FontSize = Constants.FontTiny
        };
        _inputText.TextChanged += (_, _) => { _error.IsVisible = false; };

        var cancelBtn = DialogBase.ActionButton("Cancelar", null, Close);
        cancelBtn.Width = 60;
        var okBtn = DialogBase.ActionButton("OK", null, () =>
        {
            if (string.IsNullOrWhiteSpace(_inputText.Text))
            {
                _error.Text = "O nome é obrigatório.";
                _error.IsVisible = true;
                return;
            }
            _error.IsVisible = false;
            Result = _inputText.Text;
            Close(true);
        }, accent: true);
        okBtn.Width = 60;

        var content = new StackPanel
        {
            Spacing = 12,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        content.Children.Add(_promptText);
        content.Children.Add(_inputText);
        content.Children.Add(_error);

        // O título vem da propriedade Title (definida em Show() ou no construtor).
        this.Content = BuildContentDialog(content, cancelBtn, okBtn);
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        _error.IsVisible = false;
        // Dá foco no input e seleciona todo o texto já existente.
        Dispatcher.UIThread.Post(() =>
        {
            _inputText.Focus();
            _inputText.SelectAll();
        });
    }

    public static async Task<string?> Show(string prompt, string title = "Nova aba", string initialValue = "")
    {
        var dlg = new TextInputDialog { Title = title };
        dlg._promptText.Text = prompt;
        dlg._inputText.Text = initialValue;
        await dlg.ShowDialog(TopWindow());
        return dlg.Result;
    }
}
