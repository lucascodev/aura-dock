using System.Windows.Threading;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing;

internal sealed class ThemeEditor
{
    private readonly EditHistory<ShellTheme> history;
    private readonly IThemeRepository themes;
    private readonly StyleSwitcher styles;
    private readonly Action<ShellTheme> preview;
    private readonly DispatcherTimer previewTimer = new() { Interval = TimeSpan.FromMilliseconds(60) };
    private readonly DispatcherTimer saveTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };

    public ThemeEditor(IThemeRepository themes, StyleSwitcher styles, Action<ShellTheme> preview)
    {
        this.themes = themes;
        this.styles = styles;
        this.preview = preview;
        history = new EditHistory<ShellTheme>(themes.Load());
        previewTimer.Tick += (_, _) => ShowPreview();
        saveTimer.Tick += (_, _) => Save();
    }

    public event Action? Changed;
    public event Action? Replaced;

    public ShellTheme Theme => history.Current;
    public bool CanUndo => history.CanUndo;

    public void Edit(Func<ShellTheme, ShellTheme> change, object? group = null)
    {
        history.Apply(ThemeSanitizer.Sanitize(change(Theme)), group);
        Publish();
    }

    public void EndGroup() => history.EndGroup();

    public void Replace(ShellTheme theme)
    {
        history.Apply(theme);
        Publish();
        Replaced?.Invoke();
    }

    public void SwitchStyle(ShellStyle style)
    {
        if (style != Theme.Style) Replace(styles.Switch(Theme, style));
    }

    public void Undo()
    {
        history.Undo();
        Publish();
        Replaced?.Invoke();
    }

    public void Flush()
    {
        if (saveTimer.IsEnabled) Save();
    }

    private void Publish()
    {
        if (!previewTimer.IsEnabled) previewTimer.Start();
        saveTimer.Stop();
        saveTimer.Start();
        Changed?.Invoke();
    }

    private void ShowPreview()
    {
        previewTimer.Stop();
        preview(Theme);
    }

    private void Save()
    {
        saveTimer.Stop();
        themes.Save(Theme);
    }
}
