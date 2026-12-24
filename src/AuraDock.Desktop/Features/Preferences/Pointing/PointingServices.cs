using AuraDock.UseCases.Computer.Pointing;

namespace AuraDock.Desktop.Features.Preferences.Pointing;

internal sealed record PointingServices(IInputPreferences Input, IPointerColor Color, IKeyboardLayouts Layouts);
