using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using ShortcutDesktop.Services;

namespace ShortcutDesktop.Views;

public class MessageDialog : DialogBase
{
    private readonly TextBlock _messageText;

    public MessageDialog()
    {
        Title = "Mensagem";
        Width = Constants.DialogMessageWidth;
        SizeToContent = SizeToContent.Height;

        _messageText = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Foreground = Res("TextPrimary"),
            FontSize = Constants.FontTiny
        };

        var okBtn = DialogBase.ActionButton("OK", null, Close);

        this.Content = BuildContentDialog(_messageText, okBtn);
    }

    public static async Task Show(string message, string title = "Mensagem")
    {
        var dlg = new MessageDialog { Title = title };
        dlg._messageText.Text = message;
        await dlg.ShowDialog(TopWindow());
    }
}
