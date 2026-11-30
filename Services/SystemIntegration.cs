using System.Runtime.InteropServices;

namespace ShortcutDesktop.Services;

public static class SystemIntegration
{
    private static string AutostartFile
    {
        get
        {
            var xdg = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            var root = string.IsNullOrEmpty(xdg)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config")
                : xdg;
            return Path.Combine(root, "autostart", "shortcutdesktop.desktop");
        }
    }

    public static void SetAutostart(bool enabled)
    {
        try
        {
            if (!enabled)
            {
                if (File.Exists(AutostartFile)) File.Delete(AutostartFile);
                return;
            }

            var exe = Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "ShortcutDesktop");
            Directory.CreateDirectory(Path.GetDirectoryName(AutostartFile)!);
            File.WriteAllText(AutostartFile,
                "[Desktop Entry]\n" +
                "Type=Application\n" +
                "Name=Shortcut Desktop\n" +
                "Comment=Painel de atalhos para a área de trabalho\n" +
                $"Exec=\"{exe}\" --hidden\n" +
                "Icon=user-bookmarks\n" +
                "Terminal=false\n" +
                "X-GNOME-Autostart-enabled=true\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao configurar autostart: {ex.Message}");
        }
    }

    // Pede ao gerenciador de janelas (X11) para manter a janela abaixo das demais.
    // Em Wayland puro não há equivalente; nesse caso não faz nada.
    public static void SetKeepBelow(IntPtr xid, bool below)
    {
        if (xid == IntPtr.Zero || !OperatingSystem.IsLinux()) return;
        IntPtr display = IntPtr.Zero;
        IntPtr ev = IntPtr.Zero;
        try
        {
            display = XOpenDisplay(IntPtr.Zero);
            if (display == IntPtr.Zero) return;

            var root = XDefaultRootWindow(display);
            var wmState = XInternAtom(display, "_NET_WM_STATE", false);
            var wmBelow = XInternAtom(display, "_NET_WM_STATE_BELOW", false);

            ev = Marshal.AllocHGlobal(192);
            for (var i = 0; i < 192; i += 8) Marshal.WriteInt64(ev, i, 0);
            Marshal.WriteInt32(ev, 0, 33); // ClientMessage
            Marshal.WriteInt32(ev, 16, 1);
            Marshal.WriteIntPtr(ev, 24, display);
            Marshal.WriteIntPtr(ev, 32, xid);
            Marshal.WriteIntPtr(ev, 40, wmState);
            Marshal.WriteInt32(ev, 48, 32);
            Marshal.WriteInt64(ev, 56, below ? 1 : 0);
            Marshal.WriteInt64(ev, 64, wmBelow.ToInt64());
            Marshal.WriteInt64(ev, 80, 1);

            XSendEvent(display, root, false, new IntPtr((1 << 20) | (1 << 19)), ev);
            XFlush(display);
        }
        catch { }
        finally
        {
            if (ev != IntPtr.Zero) Marshal.FreeHGlobal(ev);
            if (display != IntPtr.Zero) XCloseDisplay(display);
        }
    }

    [DllImport("libX11.so.6")] private static extern IntPtr XOpenDisplay(IntPtr name);
    [DllImport("libX11.so.6")] private static extern int XCloseDisplay(IntPtr display);
    [DllImport("libX11.so.6")] private static extern IntPtr XDefaultRootWindow(IntPtr display);
    [DllImport("libX11.so.6")] private static extern IntPtr XInternAtom(IntPtr display, string name, bool onlyIfExists);
    [DllImport("libX11.so.6")] private static extern int XSendEvent(IntPtr display, IntPtr window, bool propagate, IntPtr mask, IntPtr ev);
    [DllImport("libX11.so.6")] private static extern int XFlush(IntPtr display);
}
