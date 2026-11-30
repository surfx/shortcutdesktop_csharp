using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using ShortcutDesktop.Services;

namespace ShortcutDesktop.Views;

public class ConfirmDialog : DialogBase
{
    private readonly TextBlock _messageText;
    public bool? Result { get; private set; }

    public ConfirmDialog()
    {
        Title = "Confirmação";
        Width = Constants.DialogConfirmWidth;
        SizeToContent = SizeToContent.Height;

        _messageText = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Foreground = Res("TextPrimary"),
            FontSize = Constants.FontTiny
        };

        var noBtn = DialogBase.ActionButton("Não", null, () => { Result = false; Close(false); });
        var yesBtn = DialogBase.ActionButton("Sim", null, () => { Result = true; Close(true); }, accent: true);

        this.Content = BuildContentDialog(_messageText, noBtn, yesBtn);
    }

    public static async Task<bool?> Show(string message, string title = "Confirmação")
    {
        var dlg = new ConfirmDialog { Title = title };
        dlg._messageText.Text = message;
        await dlg.ShowDialog(TopWindow());
        return dlg.Result;
    }
}
