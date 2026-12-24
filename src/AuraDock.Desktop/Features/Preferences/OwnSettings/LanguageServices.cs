using AuraDock.UseCases.Languages;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed record LanguageServices(AppLanguage Language, Action Restart);
