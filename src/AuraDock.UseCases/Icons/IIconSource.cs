using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Icons;

public interface IIconSource
{
    IconPixels? GetIcon(string target, int size);
}
