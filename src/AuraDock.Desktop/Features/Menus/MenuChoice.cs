using System.Windows.Media;

namespace AuraDock.Desktop.Features.Menus;

// One circle of a row of colors.
internal sealed record MenuChoice(string Name, Brush Color, bool IsChosen, Action Execute);
