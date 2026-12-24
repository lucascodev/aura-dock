using AuraDock.Domain.DesktopArea.Widgets;

namespace AuraDock.UseCases.DesktopArea;

public interface IWidgetRepository
{
    // Null means that widgets were never set up, unlike an empty list, which means all were removed.
    IReadOnlyList<WidgetPlacement>? Load();
    void Save(IReadOnlyList<WidgetPlacement> widgets);
}
