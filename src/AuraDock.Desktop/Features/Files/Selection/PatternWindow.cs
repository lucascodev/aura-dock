using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Text;

namespace AuraDock.Desktop.Features.Files.Selection;

// Tells how many items the pattern finds while the person types.
internal sealed class PatternWindow : PromptWindow
{
    private const double WindowWidth = 420;

    private readonly IReadOnlyList<string> names;
    private readonly TextBox input;
    private readonly TextBlock summary = new() { FontSize = 12, Opacity = 0.7, Margin = new Thickness(2, 10, 0, 0), TextWrapping = TextWrapping.Wrap };

    public PatternWindow(IReadOnlyList<string> names, ShellTheme theme) : base(T("Select by pattern"), theme, WindowWidth)
    {
        this.names = names;
        input = new TextBox { Style = (Style)Application.Current.FindResource("Field") }.WithPlaceholder("*.jpg");
        input.TextChanged += (_, _) => UpdateSummary();
        SetContent(T("Select"), input, summary);
        UpdateSummary();
        Loaded += (_, _) => input.Focus();
    }

    public NamePattern Pattern => new(input.Text);

    protected override void Confirm()
    {
        if (CanConfirm) DialogResult = true;
    }

    private void UpdateSummary()
    {
        var count = names.Count(Pattern.Matches);
        CanConfirm = count > 0;
        summary.Text = input.Text.Trim().Length == 0
            ? T("The * replaces any text, and the ? a single letter. Use ; between several patterns, such as *.jpg; *.png")
            : count switch
            {
                0 => T("No items found"),
                1 => T("1 item"),
                _ => T($"{count} items")
            };
    }
}
