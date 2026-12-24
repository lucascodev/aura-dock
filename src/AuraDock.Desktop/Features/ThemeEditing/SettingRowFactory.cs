using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Features.ThemeEditing.Definitions;

namespace AuraDock.Desktop.Features.ThemeEditing;

internal sealed class SettingRowFactory(ThemeEditor editor)
{
    public FrameworkElement Create(SettingDefinition definition) => definition switch
    {
        RangeSetting range => CreateRange(range),
        ToggleSetting toggle => CreateToggle(toggle),
        ChoiceSetting choice => CreateChoice(choice),
        ListSetting list => CreateList(list),
        InformationSetting information => CreateInformation(information),
        ColorSetting color => CreateRow(color, null, new ColorPicker(color, editor)),
        _ => throw new NotSupportedException(definition.GetType().Name)
    };

    private FrameworkElement CreateRange(RangeSetting setting)
    {
        var current = Math.Clamp(setting.Get(editor.Theme), setting.Minimum, setting.Maximum);
        var output = new TextBlock { Text = Format(setting, current), FontWeight = FontWeights.SemiBold };
        var slider = new Slider
        {
            Minimum = setting.Minimum,
            Maximum = setting.Maximum,
            TickFrequency = setting.Step,
            SmallChange = setting.Step,
            LargeChange = setting.Step * 5,
            IsSnapToTickEnabled = true,
            IsMoveToPointEnabled = true,
            Value = current,
            Margin = new Thickness(0, 6, 0, 0)
        };
        slider.ValueChanged += (_, arguments) =>
        {
            output.Text = Format(setting, arguments.NewValue);
            editor.Edit(theme => setting.Set(theme, arguments.NewValue), setting);
        };
        slider.AddHandler(Thumb.DragCompletedEvent, new DragCompletedEventHandler((_, _) => editor.EndGroup()));
        return CreateRow(setting, output, slider);
    }

    private FrameworkElement CreateToggle(ToggleSetting setting)
    {
        var toggle = new CheckBox { IsChecked = setting.Get(editor.Theme), Style = (Style)Application.Current.FindResource("Switch") };
        toggle.Click += (_, _) => editor.Edit(theme => setting.Set(theme, toggle.IsChecked == true));
        return CreateRow(setting, toggle, null);
    }

    private FrameworkElement CreateChoice(ChoiceSetting setting)
    {
        var options = new WrapPanel { Margin = new Thickness(0, 8, 0, -6) };
        RenderOptions();
        return CreateRow(setting, null, options);

        void RenderOptions()
        {
            options.Children.Clear();
            foreach (var option in setting.Options)
            {
                options.Children.Add(PillButton.Create(option.Text, () =>
                {
                    editor.Edit(option.Select);
                    RenderOptions();
                }, option.IsSelected(editor.Theme)));
            }
        }
    }

    private FrameworkElement CreateList(ListSetting setting)
    {
        var items = new WrapPanel { Margin = new Thickness(0, 8, 0, -6) };
        RenderItems();
        return CreateRow(setting, null, items);

        void RenderItems()
        {
            items.Children.Clear();
            var values = setting.Get(editor.Theme);
            if (values.Count == 0) items.Children.Add(new TextBlock { Text = setting.EmptyText, Opacity = 0.65, Margin = new Thickness(0, 0, 0, 6) });
            foreach (var value in values)
            {
                items.Children.Add(PillButton.Create($"{value}  ✕", () =>
                {
                    editor.Edit(theme => setting.Set(theme, setting.Get(theme).Where(item => item != value).ToList()));
                    RenderItems();
                }));
            }
        }
    }

    private FrameworkElement CreateInformation(InformationSetting setting)
    {
        var lines = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };
        lines.Loaded += (_, _) => editor.Changed += RenderLines;
        lines.Unloaded += (_, _) => editor.Changed -= RenderLines;
        RenderLines();
        return CreateRow(setting, null, lines);

        void RenderLines()
        {
            lines.Children.Clear();
            foreach (var (name, value) in setting.Get(editor.Theme))
            {
                var keys = new TextBlock { Text = value, FontWeight = FontWeights.SemiBold };
                DockPanel.SetDock(keys, System.Windows.Controls.Dock.Right);
                var line = new DockPanel { Margin = new Thickness(0, 3, 0, 3) };
                line.Children.Add(keys);
                line.Children.Add(new TextBlock { Text = name, Opacity = 0.8 });
                lines.Children.Add(line);
            }
        }
    }

    private static Border CreateRow(SettingDefinition definition, UIElement? side, UIElement? below) =>
        SettingRow.Create(definition.Label, definition.Note, side, below);

    private static string Format(RangeSetting setting, double value) => $"{value:0}{setting.Unit}";
}
