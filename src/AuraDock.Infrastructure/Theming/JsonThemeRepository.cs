using AuraDock.Domain.Theming;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Theming;

namespace AuraDock.Infrastructure.Theming;

public sealed class JsonThemeRepository(ConfigurationFolder folder) : IThemeRepository
{
    private readonly JsonStore store = new(folder, folder.ThemeFile);
    private ShellTheme lastValid = new();

    // While the person edits the file by hand it may be broken for a moment, and the last theme stays.
    public ShellTheme Load()
    {
        if (!store.Exists) store.Write(lastValid);
        else if (store.Read<ShellTheme>() is { } theme) lastValid = ThemeSanitizer.Sanitize(theme);
        return lastValid;
    }

    public void Save(ShellTheme theme)
    {
        lastValid = theme;
        store.Write(theme);
    }
}
