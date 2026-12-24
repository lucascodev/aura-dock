using System.Collections.Specialized;
using System.IO;
using System.Windows;

namespace AuraDock.Desktop.Features.Files.Selection;

// Uses the standard Windows format, so files can be pasted to and from Explorer.
internal static class FileClipboard
{
    private const string EffectFormat = "Preferred DropEffect";

    public static bool HasFiles => Clipboard.ContainsFileDropList();

    public static void Set(IEnumerable<string> paths, bool isCut)
    {
        var files = new StringCollection();
        files.AddRange(paths.ToArray());
        var data = new DataObject();
        data.SetFileDropList(files);
        data.SetData(EffectFormat, new MemoryStream(BitConverter.GetBytes((int)(isCut ? DragDropEffects.Move : DragDropEffects.Copy))));
        Clipboard.SetDataObject(data, true);
    }

    public static (IReadOnlyList<string> Paths, bool IsCut) Get()
    {
        var paths = Clipboard.GetFileDropList().Cast<string>().ToList();
        var isCut = Clipboard.GetData(EffectFormat) is MemoryStream stream && (stream.ReadByte() & (int)DragDropEffects.Move) != 0;
        return (paths, isCut);
    }

    public static void Clear() => Clipboard.Clear();
}
