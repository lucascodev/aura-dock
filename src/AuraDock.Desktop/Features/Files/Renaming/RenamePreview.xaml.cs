using System.Windows.Controls;

namespace AuraDock.Desktop.Features.Files.Renaming;

public partial class RenamePreview : UserControl
{
    public RenamePreview() => InitializeComponent();

    internal void Show(IReadOnlyList<RenameRow> rows)
    {
        RowsList.ItemsSource = rows;
        // With many items, the problem may be far below.
        if (rows.FirstOrDefault(row => row.HasProblem) is { } problem) RowsList.ScrollIntoView(problem);
    }
}
