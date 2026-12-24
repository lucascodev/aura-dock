using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Tags;

internal static class TagEntry
{
    public static MenuEntry Create(IReadOnlyList<FileItemViewModel> selection, FolderCommands commands) => new("", null)
    {
        Choices = Enum.GetValues<TagColor>().Select(tag => new MenuChoice(
            TagLocation.GetName(tag),
            TagPalette.GetBrush(tag),
            selection.All(item => item.Tags.Contains(tag)),
            () => commands.ToggleTag(selection, tag))).ToList()
    };
}
