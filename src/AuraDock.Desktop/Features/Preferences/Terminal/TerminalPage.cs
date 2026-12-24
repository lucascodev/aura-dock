using AuraDock.Desktop.Features.Terminal;

namespace AuraDock.Desktop.Features.Preferences.Terminal;

internal sealed class TerminalPage(TerminalServices terminal, PageContext page) : IPreferencePage
{
    public const string Title = "Terminal";

    public PreferencePage Create() => new(Title, "\uE756", "#30303A", () => []) { CreateView = () => new TerminalPreferencesView(terminal, page.Theme, page.Owner) };
}
