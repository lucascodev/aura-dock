using System.IO;
using System.Windows;

namespace AuraDock.Desktop.Features.Files.Selection;

internal static class FileDrop
{
    public static void Run(DragEventArgs arguments, string target, FolderCommands commands)
    {
        if (arguments.Data.GetData(DataFormats.FileDrop) is not string[] { Length: > 0 } paths) return;
        if (paths.Contains(target, StringComparer.OrdinalIgnoreCase)) return;
        // Same rule as Explorer: moving is the default only inside one drive.
        var isSameDrive = string.Equals(Path.GetPathRoot(paths[0]), Path.GetPathRoot(target), StringComparison.OrdinalIgnoreCase);
        var isCopy = arguments.KeyStates.HasFlag(DragDropKeyStates.ControlKey) || !isSameDrive;
        var isAlreadyThere = !isCopy && paths.All(path => string.Equals(Path.GetDirectoryName(path), target.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase));
        if (!isAlreadyThere) commands.Drop(paths, target, isCopy);
    }
}
