using System.Windows;

namespace AuraDock.Desktop.Common.Dialogs;

// "No" is always the default answer, so that Enter by accident changes nothing.
internal static class Confirmation
{
    public static bool Ask(Window? owner, string question, string title, bool isRisky = false)
    {
        var image = isRisky ? MessageBoxImage.Warning : MessageBoxImage.Question;
        var answer = owner is null
            ? MessageBox.Show(question, title, MessageBoxButton.YesNo, image, MessageBoxResult.No)
            : MessageBox.Show(owner, question, title, MessageBoxButton.YesNo, image, MessageBoxResult.No);
        return answer == MessageBoxResult.Yes;
    }
}
