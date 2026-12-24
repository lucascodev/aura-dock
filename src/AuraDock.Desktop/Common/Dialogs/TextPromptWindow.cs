using System.IO;
using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Dialogs;

internal sealed class TextPromptWindow : PromptWindow
{
    private const double PromptWidth = 420;
    private readonly TextBox input;

    public TextPromptWindow(string title, string value, ShellTheme theme, string placeholder = "") : base(title, theme, PromptWidth)
    {
        input = new TextBox { Text = value, Style = (Style)Application.Current.FindResource("Field") }.WithPlaceholder(placeholder);
        SetContent(T("Confirm"), input);
        Loaded += (_, _) =>
        {
            input.Focus();
            input.Select(0, Path.GetFileNameWithoutExtension(value).Length);
        };
    }

    public string Value => input.Text.Trim();
}
