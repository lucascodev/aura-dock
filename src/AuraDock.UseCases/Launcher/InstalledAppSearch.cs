using System.Globalization;
using AuraDock.UseCases.Common.Text;

namespace AuraDock.UseCases.Launcher;

public static class InstalledAppSearch
{
    private const int MinimumLengthForInnerMatch = 3;
    private const CompareOptions Options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
    private static readonly char[] WordSeparators = [' ', '-', '_', '.', '(', ')', '+'];

    private enum Relevance { NameStart, WordStart, Inner, None }

    public static IReadOnlyList<InstalledApp> Find(IReadOnlyList<InstalledApp> apps, string text)
    {
        var query = text.Trim();
        if (query.Length == 0) return apps;

        return apps
            .Select(app => (App: app, Relevance: GetRelevance(app.Name, query)))
            .Where(match => match.Relevance != Relevance.None)
            .OrderBy(match => match.Relevance)
            .Select(match => match.App)
            .ToList();
    }

    private static Relevance GetRelevance(string name, string query)
    {
        var comparer = CultureInfo.CurrentCulture.CompareInfo;
        if (comparer.IsPrefix(name, query, Options)) return Relevance.NameStart;

        for (var i = 1; i < name.Length; i++)
        {
            if (WordSeparators.Contains(name[i - 1]) && comparer.IsPrefix(name[i..], query, Options)) return Relevance.WordStart;
        }

        var allowsInnerMatch = query.Length >= MinimumLengthForInnerMatch;
        return allowsInnerMatch && TextMatch.Contains(name, query) ? Relevance.Inner : Relevance.None;
    }
}
