using AuraDock.Domain.Theming;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Theming;

namespace AuraDock.Infrastructure.Theming;

public sealed class JsonStyleRepository(ConfigurationFolder folder) : IStyleRepository
{
    public ShellTheme? Load(ShellStyle style) => OpenStore(style).Read<ShellTheme>() is { } theme ? ThemeSanitizer.Sanitize(theme) with { Style = style } : null;

    public void Save(ShellTheme theme) => OpenStore(theme.Style).Write(theme);

    private JsonStore OpenStore(ShellStyle style) => new(folder, folder.GetStyleFile(style.ToString()));
}
