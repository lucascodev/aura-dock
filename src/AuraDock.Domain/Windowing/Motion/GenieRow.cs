namespace AuraDock.Domain.Windowing.Motion;

// One horizontal line of the window while it is pulled into the dock. Source goes from 0 at the top to 1 at the bottom.
public readonly record struct GenieRow(double Source, double Left, double Right, double Y);
