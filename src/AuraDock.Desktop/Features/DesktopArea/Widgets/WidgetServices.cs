using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Features.Tasks;
using AuraDock.UseCases.DesktopArea;
using AuraDock.UseCases.Media;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed record WidgetServices(IWidgetRepository Repository, IMediaControl Media, MachineLoadSources Load, GlassRenderer Glass, Action OpenTaskManager);
