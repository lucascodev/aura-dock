using System.Collections;
using System.Text;

namespace AuraDock.Infrastructure.Terminal;

internal static class EnvironmentBlock
{
    // Windows expects "name=value" pairs in order, each ending with a null character, and one more at the end.
    public static string Create(IReadOnlyDictionary<string, string> extra)
    {
        var all = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (DictionaryEntry entry in Environment.GetEnvironmentVariables()) all[(string)entry.Key] = (string?)entry.Value ?? "";
        foreach (var (name, value) in extra) all[name] = value;

        var block = new StringBuilder();
        foreach (var (name, value) in all) block.Append(name).Append('=').Append(value).Append('\0');
        return block.Append('\0').ToString();
    }
}
