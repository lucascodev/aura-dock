namespace AuraDock.UseCases.Computer.Sound;

// Browsers and other apps play through several processes, and all of them are treated as one.
public sealed record AppVolume(string ProcessPath, string Name, double Level, bool IsMuted);
