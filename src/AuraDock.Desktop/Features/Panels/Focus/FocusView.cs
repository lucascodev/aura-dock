using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;

namespace AuraDock.Desktop.Features.Panels.Focus;

internal sealed class FocusView : DockPanel
{
    private readonly FocusSession session;
    private readonly PopupBrushes brushes;

    public FocusView(FocusSession session, PopupBrushes brushes)
    {
        this.session = session;
        this.brushes = brushes;
        LastChildFill = false;
        Margin = new Thickness(0, 12, 0, 0);
        Loaded += (_, _) => session.Changed += Render;
        Unloaded += (_, _) => session.Changed -= Render;
        Render();
    }

    private void Render()
    {
        Children.Clear();
        var toggle = PanelButton.Create(session.IsRunning ? T("Stop") : T("Focus"), brushes, session.Toggle, session.IsRunning);
        SetDock(toggle, System.Windows.Controls.Dock.Right);
        Children.Add(toggle);

        if (session.IsRunning)
        {
            Children.Add(CreateText(session.Remaining.ToString(session.Remaining.TotalHours >= 1 ? @"h\:mm\:ss" : @"mm\:ss")));
            return;
        }
        Children.Add(PanelButton.Create("−", brushes, () => session.Adjust(-1)));
        Children.Add(CreateText(T($"{session.Minutes} minutes")));
        Children.Add(PanelButton.Create("+", brushes, () => session.Adjust(1)));
    }

    private static TextBlock CreateText(string text) =>
        new() { Text = text, FontWeight = FontWeights.SemiBold, Margin = new Thickness(10, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center };
}
