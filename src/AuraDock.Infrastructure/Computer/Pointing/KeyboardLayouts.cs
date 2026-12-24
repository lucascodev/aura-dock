using System.Globalization;
using System.Text;
using AuraDock.Infrastructure.Native.Keys;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Pointing;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Pointing;

public sealed class KeyboardLayouts : IKeyboardLayouts
{
    private const string LayoutsKey = @"SYSTEM\CurrentControlSet\Control\Keyboard Layouts\";
    private static readonly string[] Common = ["0416:00010416", "0416:00000416", "0416:00020409", "0409:00000409", "0409:00020409"];

    public IReadOnlyList<KeyboardLayout> GetEnabled()
    {
        var count = InputDll.EnumEnabledLayoutOrTip(null, null, null, null, 0);
        if (count == 0) return [];
        var profiles = new LayoutProfile[count];
        InputDll.EnumEnabledLayoutOrTip(null, null, null, profiles, count);
        return profiles
            .Where(profile => !string.IsNullOrEmpty(profile.Id) && (profile.Flags & LayoutProfile.IsDisabled) == 0)
            .Select(profile => new KeyboardLayout(profile.Id, GetName(profile.Id), (profile.Flags & LayoutProfile.IsDefault) != 0))
            .DistinctBy(layout => layout.Id, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public IReadOnlyList<KeyboardLayout> GetSuggested()
    {
        var enabled = GetEnabled().Select(layout => layout.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return Common.Where(id => !enabled.Contains(id)).Select(id => new KeyboardLayout(id, GetName(id), false)).ToList();
    }

    public void SetDefault(string id) => Check(InputDll.SetDefaultLayoutOrTip(id, 0));

    public void Add(string id) => Check(InputDll.InstallLayoutOrTip(id, 0));

    public void Remove(string id) => Check(InputDll.InstallLayoutOrTip(id, InputDll.Uninstall));

    private static void Check(bool isAccepted)
    {
        if (!isAccepted) throw new InvalidOperationException(T("The keyboard layout could not be changed."));
    }

    private static string GetName(string id)
    {
        var parts = id.Split(':', 2);
        var language = int.TryParse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code) ? GetLanguage(code) : parts[0];
        var layout = parts.Length == 2 ? ReadLayoutName(parts[1]) : null;
        return layout is null ? language : $"{layout}, {language}";
    }

    private static string GetLanguage(int code)
    {
        try
        {
            return CultureInfo.GetCultureInfo(code).NativeName;
        }
        catch (Exception exception) when (exception is CultureNotFoundException or ArgumentOutOfRangeException)
        {
            return code.ToString("X4", CultureInfo.InvariantCulture);
        }
    }

    private static string? ReadLayoutName(string layout)
    {
        using var key = Registry.LocalMachine.OpenSubKey(LayoutsKey + layout);
        if (key?.GetValue("Layout Display Name") is string source)
        {
            var text = new StringBuilder(260);
            if (ShlwApi.SHLoadIndirectString(source, text, (uint)text.Capacity, 0) == 0 && text.Length > 0) return text.ToString();
        }
        return key?.GetValue("Layout Text") as string;
    }
}
