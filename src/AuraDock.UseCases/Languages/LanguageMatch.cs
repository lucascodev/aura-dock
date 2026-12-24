using System.Globalization;

namespace AuraDock.UseCases.Languages;

public static class LanguageMatch
{
    // Someone with Windows in the Portuguese of Portugal understands the one of Brazil better than English.
    public static LanguageOption Find(IReadOnlyList<LanguageOption> options, string chosen, CultureInfo windows) =>
        options.FirstOrDefault(option => option.Code == chosen)
        ?? options.FirstOrDefault(option => option.Code == windows.Name)
        ?? options.FirstOrDefault(option => GetBase(option.Code) == GetBase(windows.Name))
        ?? options[0];

    private static string GetBase(string code) => code.Split('-')[0];
}
