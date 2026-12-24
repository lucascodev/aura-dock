namespace AuraDock.UseCases.Shortcuts;

// The key is a virtual key code of Windows, which for letters and digits is the character itself.
public readonly record struct KeyCombination(HeldModifiers Held, int Key)
{
    // Pressed and released with nothing else in between.
    public static KeyCombination WindowsAlone { get; } = new(HeldModifiers.Windows, 0);
}
