namespace AuraDock.Domain.Windowing.Headers;

// Full replaces the whole title bar.
// Buttons replaces the area of the window buttons, in apps that draw their own header.
// Dots covers only the symbol of each button, in apps that do not tell where their buttons are.
public enum HeaderCoverage { Full, Buttons, Dots }
