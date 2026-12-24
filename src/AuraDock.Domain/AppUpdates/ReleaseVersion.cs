using System.Globalization;

namespace AuraDock.Domain.AppUpdates;

// A version such as 1.2.3, or 1.2.3-beta for one that comes before it.
public sealed record ReleaseVersion(int Major, int Minor, int Patch, bool IsPreview = false)
{
    private const int PartCount = 3;

    public static ReleaseVersion? Parse(string text)
    {
        var pieces = text.TrimStart('v').Split('-', 2);
        var parts = pieces[0].Split('.');
        if (parts.Length != PartCount) return null;
        var numbers = new int[PartCount];
        for (var index = 0; index < PartCount; index++)
        {
            if (!int.TryParse(parts[index], NumberStyles.None, CultureInfo.InvariantCulture, out numbers[index])) return null;
        }
        return new ReleaseVersion(numbers[0], numbers[1], numbers[2], pieces.Length > 1);
    }

    public bool IsNewerThan(ReleaseVersion other)
    {
        var order = (Major, Minor, Patch).CompareTo((other.Major, other.Minor, other.Patch));
        return order > 0 || (order == 0 && !IsPreview && other.IsPreview);
    }

    public override string ToString() => $"{Major}.{Minor}.{Patch}";
}
