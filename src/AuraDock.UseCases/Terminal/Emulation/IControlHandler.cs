namespace AuraDock.UseCases.Terminal.Emulation;

public interface IControlHandler
{
    void Print(int character);
    void Control(char character);
    void Escape(char intermediate, char final);
    void Sequence(ControlSequence sequence);
    void SystemCommand(string text);
}
