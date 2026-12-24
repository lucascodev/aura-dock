using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Domain.Files.Renaming;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Files.Renaming;

// The names appear before and after while the person types, and the files only change after the confirmation.
internal sealed class RenameWindow : PromptWindow
{
    private const double WindowWidth = 640;
    private const double PreviewHeight = 280;

    private readonly IReadOnlyList<FileItemViewModel> items;
    private readonly IReadOnlyDictionary<string, IReadOnlySet<string>> namesByFolder;
    private readonly StackPanel modes = new() { Orientation = Orientation.Horizontal };
    private readonly StackPanel fields = new() { Margin = new Thickness(0, 6, 0, 10) };
    private readonly RenamePreview preview = new() { Height = PreviewHeight };
    private readonly TextBlock summary = new() { FontSize = 12, Opacity = 0.7, Margin = new Thickness(2, 10, 0, 0) };
    private readonly TextBox find;
    private readonly TextBox replacement;
    private readonly TextBox before;
    private readonly TextBox after;
    private readonly TextBox name;
    private RenameMode mode;

    public RenameWindow(IReadOnlyList<FileItemViewModel> items, IReadOnlyDictionary<string, IReadOnlySet<string>> namesByFolder, ShellTheme theme)
        : base(T($"Rename {items.Count} items"), theme, WindowWidth)
    {
        this.items = items;
        this.namesByFolder = namesByFolder;
        find = CreateField(T("Text to replace"));
        replacement = CreateField(T("New text, or nothing to remove it"));
        before = CreateField(T("Text before the name"));
        after = CreateField(T("Text after the name"));
        name = CreateField(T("New name, such as Trip"));
        SetContent(T("Rename"), modes, fields, preview, summary);
        SelectMode(RenameMode.ReplaceText);
        Loaded += (_, _) => FocusFirstField();
    }

    public IReadOnlyList<PlannedRename> Plan { get; private set; } = [];

    protected override void Confirm()
    {
        if (CanConfirm) DialogResult = true;
    }

    private void SelectMode(RenameMode selected)
    {
        mode = selected;
        modes.Children.Clear();
        AddMode(RenameMode.ReplaceText, T("Replace text"));
        AddMode(RenameMode.AddText, T("Add text"));
        AddMode(RenameMode.NameAndNumber, T("Name and number"));

        fields.Children.Clear();
        foreach (var field in GetFields()) fields.Children.Add(field);
        FocusFirstField();
        UpdatePlan();
    }

    private void AddMode(RenameMode option, string text) => modes.Children.Add(PillButton.Create(text, () => SelectMode(option), option == mode));

    private TextBox[] GetFields() => mode switch
    {
        RenameMode.ReplaceText => [find, replacement],
        RenameMode.AddText => [before, after],
        _ => [name]
    };

    private IRenameRule CreateRule() => mode switch
    {
        RenameMode.ReplaceText => new ReplaceTextRule(find.Text, replacement.Text),
        RenameMode.AddText => new AddTextRule(before.Text, after.Text),
        _ => new NumberedNameRule(name.Text.Trim())
    };

    private void UpdatePlan()
    {
        Plan = RenamePlan.Create(items.Select(item => item.Item).ToList(), CreateRule(), namesByFolder);
        preview.Show(items.Zip(Plan, (item, rename) => new RenameRow(item, rename)).ToList());

        var problems = Plan.Count(rename => rename.Problem != RenameProblem.None);
        var changes = Plan.Count(rename => rename.HasChange);
        summary.Text = Describe(problems, changes);
        CanConfirm = problems == 0 && changes > 0;
    }

    private static string Describe(int problems, int changes) => (problems, changes) switch
    {
        (1, _) => T("1 name has a problem. Nothing is renamed until it is solved."),
        ( > 1, _) => T($"{problems} names have a problem. Nothing is renamed until they are solved."),
        (_, 0) => T("No name changes yet. The extension of the files is kept."),
        (_, 1) => T("1 name will change. The extension of the files is kept."),
        _ => T($"{changes} names will change. The extension of the files is kept.")
    };

    private TextBox CreateField(string placeholder)
    {
        var field = new TextBox { Style = (Style)Application.Current.FindResource("Field"), Margin = new Thickness(0, 0, 6, 6) }.WithPlaceholder(placeholder);
        field.TextChanged += (_, _) => UpdatePlan();
        return field;
    }

    private void FocusFirstField() => GetFields()[0].Focus();
}
