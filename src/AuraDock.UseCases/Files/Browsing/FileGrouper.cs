using System.Globalization;
using AuraDock.Domain.Common.Languages;
using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Browsing;

public static class FileGrouper
{
    private const long Megabyte = 1024 * 1024;
    private const long Gigabyte = 1024 * Megabyte;
    private const int FirstMonth = 4;
    private const int FirstYear = 20;

    // Inside each group, the items stay in the order in which they came.
    public static IReadOnlyList<(FileItem Item, string Group)> Arrange(IReadOnlyList<FileItem> sorted, FileGrouping grouping, DateTime now)
    {
        return sorted.Select(item => (Item: item, Group: GetGroup(item, grouping, now))).OrderBy(entry => entry.Group.Order).Select(entry => (entry.Item, entry.Group.Name)).ToList();
    }

    // Drives and computers have no date, no size and no type.
    public static FileGroup GetGroup(FileItem item, FileGrouping grouping, DateTime now) => item.IsLocation ? FileGroup.None : grouping switch
    {
        FileGrouping.Type => GetType(item),
        FileGrouping.Modified => GetDate(item.ModifiedAt.Date, now.Date),
        FileGrouping.Size => GetSize(item),
        _ => FileGroup.None
    };

    private static FileGroup GetType(FileItem item)
    {
        if (item.IsFolder) return new FileGroup(0, T("Folders"));
        var kind = FileKinds.GetName(item.Name);
        return new FileGroup(FileKinds.GetOrder(kind) + 1, kind);
    }

    private static FileGroup GetDate(DateTime day, DateTime today) => (today - day).Days switch
    {
        <= 0 => new FileGroup(0, T("Today")),
        1 => new FileGroup(1, T("Yesterday")),
        <= 7 => new FileGroup(2, T("Previous 7 days")),
        <= 30 => new FileGroup(3, T("Previous 30 days")),
        _ when day.Year == today.Year => new FileGroup(FirstMonth + today.Month - day.Month, GetMonth(day)),
        _ => new FileGroup(FirstYear + today.Year - day.Year, day.Year.ToString(CultureInfo.InvariantCulture))
    };

    private static FileGroup GetSize(FileItem item) => item switch
    {
        { IsFolder: true } => new FileGroup(0, T("Folders")),
        { Size: >= Gigabyte } => new FileGroup(1, T("1 GB or more")),
        { Size: >= 100 * Megabyte } => new FileGroup(2, T("100 MB to 1 GB")),
        { Size: >= Megabyte } => new FileGroup(3, T("1 MB to 100 MB")),
        { Size: > 0 } => new FileGroup(4, T("Less than 1 MB")),
        _ => new FileGroup(5, T("Empty"))
    };

    // Some languages write the months in lower case, but this is a title.
    private static string GetMonth(DateTime day)
    {
        var name = day.ToString("MMMM", Translator.Culture);
        return char.ToUpper(name[0], Translator.Culture) + name[1..];
    }
}
