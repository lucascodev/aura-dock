using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Features.ThemeEditing.Definitions;
using AuraDock.Domain.Theming.Presets;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing;

internal sealed class ThemeSectionView : StackPanel
{
    public ThemeSectionView(SettingsSection section, ThemeEditor editor, bool showsPresets)
    {
        Margin = new Thickness(24, 8, 24, 24);
        MaxWidth = 640;
        if (showsPresets)
        {
            AddStyles(editor);
            AddPresets(editor);
        }
        var rows = new SettingRowFactory(editor);
        foreach (var setting in section.Settings) Children.Add(rows.Create(setting));
    }

    private void AddStyles(ThemeEditor editor)
    {
        var styles = new WrapPanel { Margin = new Thickness(0, 8, 0, 2) };
        foreach (var (style, name) in new[] { (ShellStyle.Mac, "macOS"), (ShellStyle.Gnome, "Linux (GNOME)") })
        {
            styles.Children.Add(PillButton.Create(editor.Theme.Style == style ? $"✓ {name}" : name, () => editor.SwitchStyle(style)));
        }
        Children.Add(new TextBlock { Text = T("System style"), FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 0) });
        Children.Add(styles);
        Children.Add(new TextBlock { Text = T("Each style keeps its own settings. Aura Dock windows already open change after reopening."), FontSize = 12, Opacity = 0.65, TextWrapping = TextWrapping.Wrap });
    }

    private void AddPresets(ThemeEditor editor)
    {
        var presets = new WrapPanel { Margin = new Thickness(0, 8, 0, 4) };
        foreach (var preset in ThemePresets.Get(editor.Theme.Style))
        {
            presets.Children.Add(PillButton.Create(preset.Name, () => editor.Replace(ThemePresets.Apply(preset, editor.Theme))));
        }
        Children.Add(new TextBlock { Text = T("Variations"), Margin = new Thickness(0, 10, 0, 0) });
        Children.Add(presets);
    }
}
