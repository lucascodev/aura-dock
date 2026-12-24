namespace AuraDock.UseCases.Computer.Pointing;

// The id has the language and the layout, such as 0416:00010416.
public sealed record KeyboardLayout(string Id, string Name, bool IsDefault);
