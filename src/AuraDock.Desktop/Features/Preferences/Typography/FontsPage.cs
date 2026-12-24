namespace AuraDock.Desktop.Features.Preferences.Typography;

internal sealed class FontsPage : IPreferencePage
{
    public PreferencePage Create() => new(T("Fonts"), "\uE8D2", "#8E8E93", () => []) { CreateView = () => new FontsView(), ScrollsItself = true };
}
