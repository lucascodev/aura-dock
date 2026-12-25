using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Desktop.Features.Files.Trash;

internal sealed class TrashWindow : GlassWindow
{
    private readonly TrashView view;

    public TrashWindow(ITrash trash, ShellTheme theme) : base(T("Trash"), theme, true)
    {
        Width = 820;
        Height = 520;
        MinWidth = 600;
        MinHeight = 320;
        view = new TrashView(trash, theme);
        SetBody(view);
        Activated += (_, _) => view.Render();
    }

    protected override void OnThemeChanged(ShellTheme theme) => view.Apply(theme);
}
