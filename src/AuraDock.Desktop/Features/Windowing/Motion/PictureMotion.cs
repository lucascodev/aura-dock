using AuraDock.Domain.Windowing.Motion;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Motion;

internal sealed record PictureMotion(WindowPicture Picture, Func<double, IReadOnlyList<GenieRow>> GetRows);
