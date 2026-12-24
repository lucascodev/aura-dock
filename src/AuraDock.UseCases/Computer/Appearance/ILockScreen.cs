namespace AuraDock.UseCases.Computer.Appearance;

public interface ILockScreen
{
    // Empty when Windows picks the picture by itself.
    string GetPicture();
    Task SetPictureAsync(string path);
}
