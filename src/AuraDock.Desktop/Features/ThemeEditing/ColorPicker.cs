using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Features.ThemeEditing.Definitions;
using AuraDock.Domain.Theming.TopBar;

namespace AuraDock.Desktop.Features.ThemeEditing;

internal sealed class ColorPicker : StackPanel
{
    private const double SwatchSize = 26;

    private static readonly string[] Palette =
    [
        "#FFFFFF", "#D9DCE2", "#8A8A90", "#2B2B30", "#06120A", "#E4572E", "#FF5D8F", "#FFD166",
        "#FF9F0A", "#30D158", "#1D8A3D", "#40C8E0", "#3FA2F7", "#1464C8", "#5E5CE6", "#BF5AF2"
    ];

    private readonly ColorSetting setting;
    private readonly ThemeEditor editor;
    private readonly WrapPanel swatches = new() { Margin = new Thickness(0, 8, 0, 0) };
    private readonly TextBox input = new TextBox { Width = 96, MaxLength = 7 }.WithPlaceholder("#RRGGBB");

    public ColorPicker(ColorSetting setting, ThemeEditor editor)
    {
        this.setting = setting;
        this.editor = editor;
        input.Style = (Style)Application.Current.FindResource("Field");
        input.ToolTip = T("Code of the color, like #3FA2F7");
        input.TextChanged += (_, _) => OnTextChanged();
        Children.Add(swatches);
        Render();
    }

    private void Render()
    {
        var current = setting.Get(editor.Theme);
        swatches.Children.Clear();
        if (setting.AllowsAutomatic)
        {
            swatches.Children.Add(PillButton.Create(T("Automatic", "color"), () => Select(TopBarTheme.AutomaticColor), current == TopBarTheme.AutomaticColor));
        }
        foreach (var color in Palette) swatches.Children.Add(CreateSwatch(color, color.Equals(current, StringComparison.OrdinalIgnoreCase)));
        swatches.Children.Add(input);
        if (!input.IsKeyboardFocused) input.Text = current == TopBarTheme.AutomaticColor ? "" : current;
    }

    private Border CreateSwatch(string color, bool isSelected)
    {
        var swatch = new Border
        {
            Width = SwatchSize,
            Height = SwatchSize,
            Margin = new Thickness(0, 0, 6, 6),
            CornerRadius = new CornerRadius(SwatchSize / 2),
            Background = ThemeColors.ToBrush(color),
            BorderThickness = new Thickness(isSelected ? 3 : 1),
            Cursor = Cursors.Hand,
            ToolTip = color
        };
        swatch.SetResourceReference(Border.BorderBrushProperty, isSelected ? "Ink" : "Divider");
        swatch.MouseLeftButtonUp += (_, _) => Select(color);
        return swatch;
    }

    private void Select(string color)
    {
        editor.Edit(theme => setting.Set(theme, color));
        Render();
    }

    private void OnTextChanged()
    {
        var text = input.Text.Trim();
        var isColor = text.Length == 7 && text[0] == '#' && text.Skip(1).All(char.IsAsciiHexDigit);
        if (isColor && input.IsKeyboardFocused) editor.Edit(theme => setting.Set(theme, text.ToUpperInvariant()), setting);
    }
}
