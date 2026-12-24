namespace AuraDock.UseCases.Computer.Graphics;

public interface IGraphicsOptions
{
    bool Get(GraphicsOption option);
    void Set(GraphicsOption option, bool isOn);
    IReadOnlyList<AppGraphics> GetApps();
    void SetApp(string path, GraphicsChoice choice);
    void RemoveApp(string path);
}
