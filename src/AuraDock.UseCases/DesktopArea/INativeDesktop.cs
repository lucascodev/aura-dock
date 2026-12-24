namespace AuraDock.UseCases.DesktopArea;

public interface INativeDesktop
{
    void HideIcons();
    void ShowIcons();
    void KeepBehindApps(nint window);
    // Windows raises a window when it is clicked, and this rewrites that request before it takes effect.
    void ConstrainOrder(nint window, nint request);
}
