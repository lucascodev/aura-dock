using AuraDock.Domain.Docking;
using AuraDock.Infrastructure.Languages;

namespace AuraDock.Infrastructure.Docking;

// apps.json keeps the names in the language of the day it was written. They follow the current one until the person renames them.
public sealed class OwnEntryNames(LanguageCatalog languages)
{
    private readonly IReadOnlyList<OwnEntryName> names =
    [
        new(DockEntryKind.Files, T("Files"), languages.GetTranslations("Files")),
        new(DockEntryKind.Settings, T("Settings"), languages.GetTranslations("Settings")),
        new(DockEntryKind.RecycleBin, T("Trash"), languages.GetTranslations("Trash"))
    ];

    public DockItemDefinition Translate(DockItemDefinition definition) =>
        names.FirstOrDefault(name => name.Kind == definition.Kind && name.Translations.Contains(definition.Name)) is { } own
            ? definition with { Name = own.Current }
            : definition;

    private sealed record OwnEntryName(DockEntryKind Kind, string Current, IReadOnlyList<string> Translations);
}
