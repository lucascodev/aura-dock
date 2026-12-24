namespace AuraDock.UseCases.Computer.Appearance;

public interface IColorModeControl
{
    bool IsDark { get; }
    void SetDark(bool isDark);
}
