using AuraDock.Domain.Theming;

namespace AuraDock.UseCases.Theming;

// Keeps how each style was left, so going back to one brings its adjustments along.
public interface IStyleRepository
{
    ShellTheme? Load(ShellStyle style);
    void Save(ShellTheme theme);
}
