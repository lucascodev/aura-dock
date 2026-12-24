namespace AuraDock.UseCases.Computer.ScreenColors;

public interface IScreenColorEffect
{
    // Without a matrix the original colors come back. False when Windows refuses.
    bool Apply(float[]? matrix);
}
