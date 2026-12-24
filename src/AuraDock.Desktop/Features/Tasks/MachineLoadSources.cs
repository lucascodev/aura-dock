using AuraDock.UseCases.Tasks;

namespace AuraDock.Desktop.Features.Tasks;

internal sealed record MachineLoadSources(ISystemLoadSource System, IGraphicsLoadSource Graphics, INetworkRateSource Network);
