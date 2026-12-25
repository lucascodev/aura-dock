using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Windowing;

// One of our own windows, which follows the theme while it is open.
internal interface IThemedWindow
{
    void Apply(ShellTheme updated);
}
