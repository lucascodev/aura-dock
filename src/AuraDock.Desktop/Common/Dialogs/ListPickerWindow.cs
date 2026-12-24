using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Text;

namespace AuraDock.Desktop.Common.Dialogs;

// For choices with too many options to show side by side.
internal sealed class ListPickerWindow : PromptWindow
{
    private const double PickerWidth = 520;
    private readonly IReadOnlyList<string> options;
    private readonly TextBox search;
    private readonly ListBox list = new() { Background = Brushes.Transparent, BorderThickness = new Thickness(0), Height = 340 };

    public ListPickerWindow(string title, IReadOnlyList<string> options, string selected, ShellTheme theme) : base(title, theme, PickerWidth)
    {
        this.options = options;
        search = new TextBox { Style = (Style)Application.Current.FindResource("Field"), Margin = new Thickness(0, 0, 0, 10) }.WithPlaceholder(T("Search"));
        list.SetResourceReference(ItemsControl.ItemContainerStyleProperty, "RowContainer");
        list.SetResourceReference(ForegroundProperty, "Ink");
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
        SetContent(T("Choose"), search, list);

        search.TextChanged += (_, _) => Render();
        PreviewKeyDown += OnKeyDown;
        list.MouseDoubleClick += (_, _) => Confirm();
        Loaded += (_, _) =>
        {
            Render();
            list.SelectedItem = selected;
            list.ScrollIntoView(selected);
            search.Focus();
        };
    }

    public string? Value => list.SelectedItem as string;

    protected override void Confirm()
    {
        if (Value is not null) DialogResult = true;
    }

    private void Render()
    {
        list.ItemsSource = options.Where(option => TextMatch.Contains(option, search.Text.Trim())).ToList();
        list.SelectedIndex = 0;
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key is not (Key.Down or Key.Up)) return;
        arguments.Handled = true;
        Move(arguments.Key == Key.Down ? 1 : -1);
    }

    private void Move(int step)
    {
        if (list.Items.Count == 0) return;
        list.SelectedIndex = Math.Clamp(list.SelectedIndex + step, 0, list.Items.Count - 1);
        list.ScrollIntoView(list.SelectedItem);
    }
}
