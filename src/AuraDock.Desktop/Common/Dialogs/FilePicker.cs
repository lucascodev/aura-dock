using System.Windows;
using Microsoft.Win32;

namespace AuraDock.Desktop.Common.Dialogs;

// Null, or an empty list, when the person gives up.
internal static class FilePicker
{
    private static string Images => T("Pictures|*.jpg;*.jpeg;*.png;*.bmp");
    private static string Programs => T("Programs (*.exe)|*.exe");

    public static string? ChooseImage(Window? owner, string title) => ChooseFile(owner, title, Images);

    public static string? ChooseProgram(Window? owner, string title) => ChooseFile(owner, title, Programs);

    public static IReadOnlyList<string> ChooseImages(Window? owner, string title)
    {
        var dialog = new OpenFileDialog { Title = title, Filter = Images, Multiselect = true };
        return dialog.ShowDialog(owner) == true ? dialog.FileNames : [];
    }

    public static string? ChooseFolder(Window? owner, string title, string? start = null)
    {
        var dialog = new OpenFolderDialog { Title = title };
        if (start is not null) dialog.InitialDirectory = start;
        return dialog.ShowDialog(owner) == true ? dialog.FolderName : null;
    }

    private static string? ChooseFile(Window? owner, string title, string filter)
    {
        var dialog = new OpenFileDialog { Title = title, Filter = filter };
        return dialog.ShowDialog(owner) == true ? dialog.FileName : null;
    }
}
