using System.Net.Sockets;

namespace ShortcutDesktop.Services;

public interface ISingleInstanceService
{
    bool TryAcquire();
    void NotifyExisting();
    void Listen(Action onActivate);
    void Release();
}

// Trava por arquivo (liberada pelo SO mesmo se o processo morrer) + socket Unix
// para a segunda tentativa pedir que a instância existente apareça.
public class SingleInstanceService : ISingleInstanceService
{
    private static readonly string Dir =
        Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR") is { Length: > 0 } d ? d : System.IO.Path.GetTempPath();

    private static readonly string LockPath = System.IO.Path.Combine(Dir, "shortcutdesktop.lock");
    private static readonly string SocketPath = System.IO.Path.Combine(Dir, "shortcutdesktop.sock");

    private FileStream? _lock;
    private Socket? _listener;

    public bool TryAcquire()
    {
        try
        {
            // FileShare.None garante que apenas um processo tenha o arquivo aberto.
            // Se outro processo estiver com o arquivo aberto, lança IOException.
            _lock = new FileStream(LockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            return true;
        }
        catch (IOException)
        {
            // Arquivo bloqueado por outro processo = outra instância rodando.
            return false;
        }
        catch
        {
            // Outro erro (permissão, diretório, etc.)
            return false;
        }
    }

    public void NotifyExisting()
    {
        try
        {
            using var s = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            s.Connect(new UnixDomainSocketEndPoint(SocketPath));
            s.Send(new byte[] { 1 });
        }
        catch { }
    }

    public void Listen(Action onActivate)
    {
        try
        {
            if (File.Exists(SocketPath)) File.Delete(SocketPath);
            _listener = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            _listener.Bind(new UnixDomainSocketEndPoint(SocketPath));
            _listener.Listen(4);
        }
        catch
        {
            return;
        }

        var listener = _listener;
        var thread = new Thread(() =>
        {
            while (true)
            {
                try
                {
                    using var client = listener.Accept();
                    onActivate();
                }
                catch
                {
                    return;
                }
            }
        }) { IsBackground = true };
        thread.Start();
    }

    public void Release()
    {
        try { _listener?.Dispose(); } catch { }
        try { File.Delete(SocketPath); } catch { }
        try { _lock?.Dispose(); } catch { }
        _lock = null;
        _listener = null;
    }
}
