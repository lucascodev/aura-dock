using AuraDock.Domain.Launcher;

namespace AuraDock.Tests.Launcher;

public sealed class AppCategorizerTests
{
    // The names of the apps of Windows come in the language of Windows, whatever the one of Aura Dock.
    [Theory]
    [InlineData("Control Panel", AppCategory.System)]
    [InlineData("Painel de Controle", AppCategory.System)]
    [InlineData("Notepad", AppCategory.Office)]
    [InlineData("Bloco de Notas", AppCategory.Office)]
    [InlineData("Notepad++", AppCategory.Development)]
    [InlineData("Remote Desktop Connection", AppCategory.Internet)]
    public void KnowsTheAppsOfWindowsInBothLanguages(string name, AppCategory expected) => Assert.Equal(expected, AppCategorizer.Categorize(name));
}
