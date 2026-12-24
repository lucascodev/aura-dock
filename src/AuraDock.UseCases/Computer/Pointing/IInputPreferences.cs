namespace AuraDock.UseCases.Computer.Pointing;

public interface IInputPreferences
{
    int PointerSpeed { get; set; }
    bool PointerAcceleration { get; set; }
    int ScrollLines { get; set; }
    bool SwapsButtons { get; set; }
    int KeyRepeatSpeed { get; set; }
    int KeyRepeatDelay { get; set; }
    // From 1 to 15, as in the Windows settings.
    int PointerSize { get; set; }
    bool FindsPointerWithControl { get; set; }
    bool HidesPointerWhileTyping { get; set; }
}
