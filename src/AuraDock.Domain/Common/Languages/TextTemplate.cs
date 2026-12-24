using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace AuraDock.Domain.Common.Languages;

// Keeps the values of T($"{count} items") apart from the text, so that "{0} items" can be translated and the order can change.
[InterpolatedStringHandler]
public readonly struct TextTemplate(int literalLength, int valueCount)
{
    private readonly StringBuilder text = new(literalLength + (valueCount * 3));
    private readonly List<string> values = new(valueCount);

    public string Text => text.ToString();
    public IReadOnlyList<string> Values => values;

    public void AppendLiteral(string literal) => text.Append(literal);

    public void AppendFormatted<TValue>(TValue value) => AppendFormatted(value, null);

    public void AppendFormatted<TValue>(TValue value, string? format)
    {
        text.Append('{').Append(values.Count).Append('}');
        values.Add(value is IFormattable formattable ? formattable.ToString(format, CultureInfo.CurrentCulture) : value?.ToString() ?? "");
    }
}
