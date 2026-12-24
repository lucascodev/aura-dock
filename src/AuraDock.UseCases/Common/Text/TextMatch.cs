using System.Globalization;

namespace AuraDock.UseCases.Common.Text;

// Finds "configuracoes" inside "Configurações".
public static class TextMatch
{
    private const CompareOptions Options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

    public static bool Contains(string text, string wanted) => IndexOf(text, wanted) >= 0;

    public static int IndexOf(string text, string wanted) => CultureInfo.CurrentCulture.CompareInfo.IndexOf(text, wanted, Options);
}
