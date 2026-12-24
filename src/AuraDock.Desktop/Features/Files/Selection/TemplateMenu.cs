using System.IO;
using AuraDock.Desktop.Features.Menus;

namespace AuraDock.Desktop.Features.Files.Selection;

internal static class TemplateMenu
{
    public static MenuEntry CreateEntry(Action show) => new(T("New from template…"), show);

    public static IReadOnlyList<MenuEntry> Create(FolderCommands commands)
    {
        var templates = commands.FindTemplates();
        if (templates.Count == 0) return [new MenuEntry(T("Add templates…"), commands.OpenTemplates)];
        return
        [
            .. templates.Select(template => new MenuEntry(Path.GetFileNameWithoutExtension(template.Name), () => commands.CreateFromTemplate(template), Path.GetExtension(template.Name))),
            MenuEntry.Separator,
            new MenuEntry(T("Open the templates folder"), commands.OpenTemplates)
        ];
    }
}
