namespace AuraDock.UseCases.Computer.Display;

public interface IBrightnessControl
{
    double? GetLevel();
    void SetLevel(double level);
}
