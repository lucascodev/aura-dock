using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed class LanguageRow(LanguageServices services, PageContext page)
{
    private const string SameAsWindows = "";

    public ChoiceRow Create() => new(T("Language"), () =>
    [
        CreateItem(T("Same as Windows"), SameAsWindows),
        ..services.Language.Options.Select(option => CreateItem(option.Name, option.Code))
    ], T("Aura Dock closes and opens again to change it."));

    private ChoiceItem CreateItem(string name, string code) => new(name, services.Language.Chosen == code, () => RowActions.Run(() => Choose(code)));

    private void Choose(string code)
    {
        if (services.Language.IsInUse(code))
        {
            services.Language.Chosen = code;
            return;
        }
        if (!Confirmation.Ask(page.Owner, T("Aura Dock will close and open again in the other language. Whatever is open in its terminal will be ended.\n\nChange now?"), "Aura Dock")) return;
        services.Language.Chosen = code;
        services.Restart();
    }
}
