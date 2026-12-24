namespace AuraDock.Domain.DesktopArea.Widgets;

public sealed record WidgetPlacement(string Id, WidgetKind Kind, double Left, double Top, string Text = "");
