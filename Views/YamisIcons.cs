using System.Collections.Concurrent;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using ShortcutDesktop.Models;

namespace ShortcutDesktop.Views;

public static class YamisIcons
{
    private static readonly ConcurrentDictionary<string, Geometry?> Cache = new();

    // Geometrias vetoriais limpas (estilo Modelo A) para botões de ação da UI
    public const string EditGeometry =
        "M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25zM20.71 7.04a1.003 1.003 0 0 0 0-1.42l-2.34-2.34a1.003 1.003 0 0 0-1.42 0l-1.83 1.83 3.75 3.75 1.84-1.82z";

    public const string CloseGeometry =
        "M18.3 5.71a.996.996 0 0 0-1.41 0L12 10.59 7.11 5.7A.996.996 0 1 0 5.7 7.11L10.59 12 5.7 16.89a.996.996 0 1 0 1.41 1.41L12 13.41l4.89 4.89a.996.996 0 1 0 1.41-1.41L13.41 12l4.89-4.89c.38-.38.38-1.02 0-1.4z";

    public const string PlusGeometry =
        "M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z";

    public const string TabPlusGeometry =
        "M3 5a2 2 0 0 1 2-2h6l2 2h6a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5zm8 4v2H9v2h2v2h2v-2h2v-2h-2V9h-2z";

    public const string MinimizeGeometry =
        "M5 11h14v2H5z";

    public static PathIcon FromGeometry(string pathData, IBrush foreground, double size = 14) => new()
    {
        Data = Geometry.Parse(pathData),
        Foreground = foreground,
        Width = size,
        Height = size,
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
    };

    public static Control ForEntry(Entry entry, double size = 16)
    {
        var relativePath = entry.Type switch
        {
            EntryType.Folder => "places/scalable/folder.svg",
            EntryType.AudioFile => "mimetypes/scalable/audio-x-generic.svg",
            EntryType.TextFile => "mimetypes/scalable/text-x-plain.svg",
            EntryType.Script => "mimetypes/scalable/text-x-script.svg",
            EntryType.ScriptExternal => "mimetypes/scalable/application-x-executable-script.svg",
            _ => "mimetypes/scalable/unknown.svg"
        };

        var brush = entry.Type switch
        {
            EntryType.Folder => DialogBase.Res("Accent"),
            EntryType.Script or EntryType.ScriptExternal => DialogBase.Res("Success"),
            EntryType.AudioFile => DialogBase.Res("Danger"),
            _ => DialogBase.Res("TextPrimary")
        };

        return LoadYamisIcon(relativePath, brush, size);
    }

    public static Control LoadYamisIcon(string relativePath, IBrush foreground, double size = 15)
    {
        var geometry = Cache.GetOrAdd(relativePath, path => ResolveSvgGeometry(path));
        if (geometry != null)
        {
            return new PathIcon
            {
                Data = geometry,
                Foreground = foreground,
                Width = size,
                Height = size,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };
        }

        // Fallback seguro caso algum arquivo não exista
        return new TextBlock
        {
            Text = "•",
            Foreground = foreground,
            FontSize = size,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };
    }

    private static Geometry? ResolveSvgGeometry(string relativePath, int depth = 0)
    {
        if (depth > 5) return null;

        try
        {
            var normalized = relativePath.Replace('\\', '/').TrimStart('/');
            string? content = null;

            // 1) Tenta ler direto do disco (Assets/YAMIS ao lado do executável ou subindo diretórios até o projeto)
            var diskPath = FindDiskAssetPath(normalized);
            if (diskPath != null && File.Exists(diskPath))
            {
                var info = new FileInfo(diskPath);
                if (info.LinkTarget != null)
                {
                    var dir = Path.GetDirectoryName(normalized)?.Replace('\\', '/') ?? "";
                    var target = Path.IsPathRooted(info.LinkTarget)
                        ? info.LinkTarget
                        : (string.IsNullOrEmpty(dir) ? info.LinkTarget : $"{dir}/{info.LinkTarget}");
                    return File.Exists(target) ? ResolveSvgGeometryFromFile(target, depth + 1) : ResolveSvgGeometry(target, depth + 1);
                }
                content = File.ReadAllText(diskPath).Trim();
            }
            else
            {
                // 2) Fallback para AvaloniaResource embutido
                var uri = new Uri($"avares://ShortcutDesktop/Assets/YAMIS/{normalized}");
                if (AssetLoader.Exists(uri))
                {
                    using var stream = AssetLoader.Open(uri);
                    using var reader = new StreamReader(stream);
                    content = reader.ReadToEnd().Trim();
                }
            }

            if (string.IsNullOrEmpty(content)) return null;

            // Se o arquivo contiver apenas o nome do alvo do symlink
            if (!content.StartsWith("<"))
            {
                var dir = Path.GetDirectoryName(normalized)?.Replace('\\', '/') ?? "";
                var target = string.IsNullOrEmpty(dir) ? content : $"{dir}/{content}";
                return ResolveSvgGeometry(target, depth + 1);
            }

            return ParseSvgToGeometry(content);
        }
        catch
        {
            return null;
        }
    }

    private static Geometry? ResolveSvgGeometryFromFile(string fullPath, int depth)
    {
        if (depth > 5 || !File.Exists(fullPath)) return null;
        var content = File.ReadAllText(fullPath).Trim();
        return content.StartsWith("<") ? ParseSvgToGeometry(content) : null;
    }

    private static string? FindDiskAssetPath(string relativePath)
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", "YAMIS", relativePath),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Assets", "YAMIS", relativePath)),
            Path.Combine(Directory.GetCurrentDirectory(), "Assets", "YAMIS", relativePath)
        };

        return candidates.FirstOrDefault(File.Exists);
    }

    private static Geometry? ParseSvgToGeometry(string svgXml)
    {
        var doc = XDocument.Parse(svgXml);
        var group = new GeometryGroup();
        var hasAny = false;

        foreach (var el in doc.Descendants())
        {
            Geometry? g = el.Name.LocalName switch
            {
                "path" when !string.IsNullOrWhiteSpace(el.Attribute("d")?.Value)
                    => Geometry.Parse(el.Attribute("d")!.Value),
                "rect" => ParseRect(el),
                "circle" => ParseCircle(el),
                "polygon" => ParsePolygon(el),
                _ => null
            };

            if (g != null)
            {
                group.Children.Add(g);
                hasAny = true;
            }
        }

        return hasAny ? group : null;
    }

    private static Geometry? ParseRect(XElement el)
    {
        if (!double.TryParse(el.Attribute("x")?.Value ?? "0", System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var x) ||
            !double.TryParse(el.Attribute("y")?.Value ?? "0", System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var y) ||
            !double.TryParse(el.Attribute("width")?.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var w) ||
            !double.TryParse(el.Attribute("height")?.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var h))
            return null;

        var rx = double.TryParse(el.Attribute("rx")?.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var rxv) ? rxv : 0;
        var ry = double.TryParse(el.Attribute("ry")?.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var ryv) ? ryv : rx;

        return new RectangleGeometry(new Rect(x, y, w, h), rx, ry);
    }

    private static Geometry? ParseCircle(XElement el)
    {
        if (!double.TryParse(el.Attribute("cx")?.Value ?? "0", System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var cx) ||
            !double.TryParse(el.Attribute("cy")?.Value ?? "0", System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var cy) ||
            !double.TryParse(el.Attribute("r")?.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var r))
            return null;

        return new EllipseGeometry(new Rect(cx - r, cy - r, r * 2, r * 2));
    }

    private static Geometry? ParsePolygon(XElement el)
    {
        var ptsAttr = el.Attribute("points")?.Value;
        if (string.IsNullOrWhiteSpace(ptsAttr)) return null;

        var tokens = ptsAttr.Split([',', ' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length < 4 || tokens.Length % 2 != 0) return null;

        var poly = new PolylineGeometry { IsFilled = true };
        for (var i = 0; i < tokens.Length; i += 2)
        {
            if (double.TryParse(tokens[i], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var px) &&
                double.TryParse(tokens[i + 1], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var py))
            {
                poly.Points.Add(new Point(px, py));
            }
        }

        return poly.Points.Count >= 2 ? poly : null;
    }
}