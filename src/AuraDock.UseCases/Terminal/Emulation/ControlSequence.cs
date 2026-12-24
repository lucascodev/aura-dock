namespace AuraDock.UseCases.Terminal.Emulation;

// Example: ESC [ ? 25 h has the prefix '?', one parameter and the final character 'h'.
public sealed class ControlSequence(char prefix, char intermediate, char final, IReadOnlyList<int> parameters)
{
    public char Prefix => prefix;
    public char Intermediate => intermediate;
    public char Final => final;
    public IReadOnlyList<int> Parameters => parameters;

    // Missing and zero both mean the default in most commands.
    public int Get(int index, int fallback) => index < parameters.Count && parameters[index] > 0 ? parameters[index] : fallback;
}
