using AuraDock.Domain.Theming;
using AuraDock.UseCases.Theming;

namespace AuraDock.Tests.Theming;

internal sealed class StyleRepositoryStub : IStyleRepository
{
    private readonly Dictionary<ShellStyle, ShellTheme> saved = [];

    public ShellTheme? Load(ShellStyle style) => saved.GetValueOrDefault(style);

    public void Save(ShellTheme theme) => saved[theme.Style] = theme;
}
