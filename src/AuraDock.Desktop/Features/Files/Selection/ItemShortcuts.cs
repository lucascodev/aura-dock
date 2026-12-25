using System.Windows.Input;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Domain.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Selection;

internal sealed class ItemShortcuts(FolderCommands commands)
{
    private static readonly TagColor[] Tags = Enum.GetValues<TagColor>();

    public bool TryRun(ModifierKeys modifiers, Key key, IReadOnlyList<FileItemViewModel> selection) => modifiers switch
    {
        ModifierKeys.None => RunKey(key, selection),
        ModifierKeys.Shift when key == Key.Delete && selection.Count > 0 => Run(() => commands.DeletePermanently(selection)),
        ModifierKeys.Shift when key == Key.F5 && selection.Count > 0 => Run(() => commands.CopyToOtherSide(selection)),
        ModifierKeys.Shift when key == Key.F6 && selection.Count > 0 => Run(() => commands.MoveToOtherSide(selection)),
        ModifierKeys.Control => RunControlKey(key, selection),
        ModifierKeys.Control | ModifierKeys.Shift => RunControlShiftKey(key, selection),
        ModifierKeys.Control | ModifierKeys.Alt when key == Key.N && selection.Count > 0 => Run(() => commands.CreateFolderWith(selection)),
        ModifierKeys.Alt when key == Key.Enter && selection.Count > 0 => Run(() => commands.ShowInformation(selection)),
        ModifierKeys.Alt when FindTag(key) is { } tag && selection.Count > 0 => Run(() => commands.ToggleTag(selection, tag)),
        _ => false
    };

    private static TagColor? FindTag(Key key) => key - Key.D1 is >= 0 and var index && index < Tags.Length ? Tags[index] : null;

    private bool RunKey(Key key, IReadOnlyList<FileItemViewModel> selection) => key switch
    {
        Key.Enter when selection.Count > 0 => Run(() => commands.Open(selection)),
        Key.F2 when selection.Count > 0 => Run(() => commands.Rename(selection)),
        Key.Space when selection.Count == 1 => Run(() => commands.QuickLook(selection[0])),
        Key.Delete when selection.Count > 0 => Run(() => commands.MoveToTrash(selection)),
        _ => false
    };

    private bool RunControlKey(Key key, IReadOnlyList<FileItemViewModel> selection) => key switch
    {
        Key.C when selection.Count > 0 => Run(() => commands.Copy(selection)),
        Key.X when selection.Count > 0 => Run(() => commands.Cut(selection)),
        Key.D when selection.Count > 0 => Run(() => commands.Duplicate(selection)),
        Key.V => Run(commands.Paste),
        Key.Z => Run(commands.Undo),
        _ => false
    };

    private bool RunControlShiftKey(Key key, IReadOnlyList<FileItemViewModel> selection) => key switch
    {
        Key.N => Run(commands.CreateFolder),
        Key.C when selection.Count > 0 => Run(() => commands.CopyPaths(selection)),
        _ => false
    };

    private static bool Run(Action action)
    {
        action();
        return true;
    }
}
