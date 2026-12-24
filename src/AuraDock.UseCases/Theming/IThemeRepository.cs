using AuraDock.Domain.Theming;

namespace AuraDock.UseCases.Theming;

public interface IThemeRepository
{
    ShellTheme Load();
    void Save(ShellTheme theme);
}
