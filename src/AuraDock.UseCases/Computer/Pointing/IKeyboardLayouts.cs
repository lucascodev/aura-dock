namespace AuraDock.UseCases.Computer.Pointing;

public interface IKeyboardLayouts
{
    IReadOnlyList<KeyboardLayout> GetEnabled();
    // The most common ones in Brazil that are not in use yet.
    IReadOnlyList<KeyboardLayout> GetSuggested();
    void SetDefault(string id);
    void Add(string id);
    void Remove(string id);
}
