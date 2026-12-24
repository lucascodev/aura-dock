using System.ComponentModel;
using System.Globalization;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Pointing;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Pointing;

public sealed class PointerColor(ConfigurationFolder folder) : IPointerColor
{
    private const string CursorsKey = @"Control Panel\Cursors";
    private const string OriginalFolder = @"%SystemRoot%\cursors\";
    private const uint ReloadCursors = 0x57;

    // The ones that spin are animations with colors of their own, and stay as they are.
    private static readonly Dictionary<string, string> Files = new()
    {
        ["Arrow"] = "aero_arrow.cur",
        ["Help"] = "aero_helpsel.cur",
        ["NWPen"] = "aero_pen.cur",
        ["No"] = "aero_unavail.cur",
        ["SizeNS"] = "aero_ns.cur",
        ["SizeWE"] = "aero_ew.cur",
        ["SizeNWSE"] = "aero_nwse.cur",
        ["SizeNESW"] = "aero_nesw.cur",
        ["SizeAll"] = "aero_move.cur",
        ["UpArrow"] = "aero_up.cur",
        ["Hand"] = "aero_link.cur",
        ["Pin"] = "aero_pin.cur",
        ["Person"] = "aero_person.cur"
    };

    public string Current
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(CursorsKey);
            if (key?.GetValue("Arrow") is not string arrow || !arrow.StartsWith(folder.PointersFolder, StringComparison.OrdinalIgnoreCase)) return "";
            return $"#{Path.GetFileName(Path.GetDirectoryName(arrow))}";
        }
    }

    public void Set(string color)
    {
        var target = color.Length == 0 ? null : Create(color);
        using (var key = Registry.CurrentUser.CreateSubKey(CursorsKey))
        {
            foreach (var (name, file) in Files)
            {
                var own = target is null ? null : Path.Combine(target, file);
                key.SetValue(name, own is not null && File.Exists(own) ? own : OriginalFolder + file, RegistryValueKind.ExpandString);
            }
        }
        if (!User32.SystemParametersInfoW(ReloadCursors, 0, (nint)0, 0)) throw new Win32Exception();
    }

    private string Create(string color)
    {
        var digits = color.Trim().TrimStart('#').ToUpperInvariant();
        if (digits.Length != 6 || !int.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value)) throw new InvalidOperationException(T("Use a color in the format #RRGGBB, like #3FA2F7."));
        var target = Path.Combine(folder.PointersFolder, digits);
        Directory.CreateDirectory(target);
        var originals = Environment.ExpandEnvironmentVariables(OriginalFolder);
        var painted = 0;
        foreach (var file in Files.Values)
        {
            var source = Path.Combine(originals, file);
            if (!File.Exists(source) || CursorTint.Apply(File.ReadAllBytes(source), ((byte)(value >> 16), (byte)(value >> 8), (byte)value)) is not { } content) continue;
            File.WriteAllBytes(Path.Combine(target, file), content);
            painted++;
        }
        return painted > 0 ? target : throw new InvalidOperationException(T("The Windows pointers could not be read."));
    }
}
