using System.IO;
using System.Windows;
using AuraDock.Domain.Files.Places;

namespace AuraDock.Desktop.Features.Files.Selection;

internal static class FileDrop
{
    public static void Run(DragEventArgs arguments, string target, FolderCommands commands)
    {
        var effect = GetEffect(arguments, target);
        if (effect != DragDropEffects.None) commands.Drop(GetPaths(arguments), target, effect == DragDropEffects.Copy);
    }

    // None when there is nothing to do there.
    public static DragDropEffects GetEffect(DragEventArgs arguments, string target)
    {
        var paths = GetPaths(arguments);
        if (paths.Length == 0 || !LocationPath.AcceptsFiles(target) || paths.Contains(target, StringComparer.OrdinalIgnoreCase)) return DragDropEffects.None;
        // Same rule as Explorer: moving is the default only inside one drive.
        var isSameDrive = string.Equals(Path.GetPathRoot(paths[0]), Path.GetPathRoot(target), StringComparison.OrdinalIgnoreCase);
        if (arguments.KeyStates.HasFlag(DragDropKeyStates.ControlKey) || !isSameDrive) return DragDropEffects.Copy;
        var isAlreadyThere = paths.All(path => string.Equals(Path.GetDirectoryName(path), target.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase));
        return isAlreadyThere ? DragDropEffects.None : DragDropEffects.Move;
    }

    private static string[] GetPaths(DragEventArgs arguments) => arguments.Data.GetData(DataFormats.FileDrop) as string[] ?? [];
}
