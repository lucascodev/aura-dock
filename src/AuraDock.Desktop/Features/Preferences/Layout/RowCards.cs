using System.Windows.Controls;
using AuraDock.Desktop.Features.Preferences.Rows;

namespace AuraDock.Desktop.Features.Preferences.Layout;

// Rows that follow each other share a card. Headings and rows that are read later start a new one.
internal static class RowCards
{
    public static void Fill(Panel target, IEnumerable<PreferenceRow> rows)
    {
        RowCard? card = null;
        foreach (var row in rows)
        {
            if (row is HeadingRow or LiveRows or ViewRow)
            {
                card = null;
                target.Children.Add(PreferenceRowFactory.Create(row));
                continue;
            }
            if (card is null) target.Children.Add(card = new RowCard());
            card.Children.Add(PreferenceRowFactory.Create(row));
        }
    }
}
