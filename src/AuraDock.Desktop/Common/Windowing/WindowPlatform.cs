using AuraDock.UseCases.Windowing.Placement;
using AuraDock.UseCases.Windowing.Surfaces;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Common.Windowing;

// What the windows of Aura Dock need from the system. They are created in many places, some by the XAML, so this is set once by the composition instead of going through every constructor.
internal static class WindowPlatform
{
    private static IWindowSurfaces? surfaces;
    private static IPointer? pointer;
    private static IScreenMeter? screen;

    public static IWindowSurfaces Surfaces => surfaces ?? throw new InvalidOperationException("Call Attach first.");
    public static IPointer Pointer => pointer ?? throw new InvalidOperationException("Call Attach first.");
    public static IScreenMeter Screen => screen ?? throw new InvalidOperationException("Call Attach first.");

    public static void Attach(IWindowSurfaces newSurfaces, IPointer newPointer, IScreenMeter newScreen)
    {
        surfaces = newSurfaces;
        pointer = newPointer;
        screen = newScreen;
    }
}
