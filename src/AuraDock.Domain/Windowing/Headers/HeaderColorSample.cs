namespace AuraDock.Domain.Windowing.Headers;

// Many apps close the header with a line of another color, which the overlay has to continue.
public sealed record HeaderColorSample(string Background, string BottomLine);
