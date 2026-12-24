using AuraDock.Domain.Docking;
using AuraDock.Infrastructure.Docking;
using AuraDock.Infrastructure.Languages;

namespace AuraDock.Infrastructure.Tests.Docking;

public sealed class OwnEntryNamesTests
{
    private readonly OwnEntryNames names = new(new LanguageCatalog());

    [Theory]
    [InlineData(DockEntryKind.Files, "Arquivos", "Files")]
    [InlineData(DockEntryKind.RecycleBin, "Lixeira", "Trash")]
    [InlineData(DockEntryKind.Files, "My things", "My things")]
    [InlineData(DockEntryKind.App, "Arquivos", "Arquivos")]
    public void OnlyChangesTheNameThatAuraDockGave(DockEntryKind kind, string saved, string expected) =>
        Assert.Equal(expected, names.Translate(new DockItemDefinition { Kind = kind, Name = saved }).Name);
}
