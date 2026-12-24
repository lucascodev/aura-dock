using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Desktop.Features.Files.Trash;

internal sealed class TrashWindow : GlassWindow
{
    public TrashWindow(ITrash trash, ShellTheme theme) : base(T("Trash"), theme, true)
    {
        Width = 820;
        Height = 520;
        MinWidth = 600;
        MinHeight = 320;
        var view = new TrashView(trash, theme);
        SetBody(view);
        Activated += (_, _) => view.Render();
    }
}
