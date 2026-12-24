using System.Collections.Frozen;
using System.Globalization;

namespace AuraDock.Domain.Common.Languages;

// The dictionary goes from the English of the code to this language, and English itself needs none.
public sealed record Language(CultureInfo Culture, IReadOnlyDictionary<string, string> Texts)
{
    public static readonly Language English = new(CultureInfo.GetCultureInfo("en-US"), FrozenDictionary<string, string>.Empty);
}
