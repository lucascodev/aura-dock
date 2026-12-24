using System.Globalization;

namespace AuraDock.UseCases.Common.Formatting;

// The texts of the app are in Portuguese whatever the language of Windows.
public static class Cultures
{
    public static readonly CultureInfo Brazilian = CultureInfo.GetCultureInfo("pt-BR");
}
