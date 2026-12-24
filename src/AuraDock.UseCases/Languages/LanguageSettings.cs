namespace AuraDock.UseCases.Languages;

public sealed record LanguageSettings
{
    // Empty follows Windows.
    public string Code { get; init; } = "";
}
