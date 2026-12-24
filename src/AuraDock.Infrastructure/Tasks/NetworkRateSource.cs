using System.Diagnostics;
using System.Net.NetworkInformation;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Infrastructure.Tasks;

public sealed class NetworkRateSource : INetworkRateSource
{
    private string previousAdapter = "";
    private long previousReceived;
    private long previousSent;
    private long previousAt;

    public NetworkRate Read()
    {
        var adapter = NetworkInterface.GetAllNetworkInterfaces()
            .Where(candidate => candidate.OperationalStatus == OperationalStatus.Up && candidate.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .Where(candidate => candidate.GetIPProperties().GatewayAddresses.Count > 0)
            .OrderByDescending(candidate => candidate.GetIPStatistics().BytesReceived)
            .FirstOrDefault();
        if (adapter is null) return new NetworkRate(T("No connection"), 0, 0);

        var statistics = adapter.GetIPStatistics();
        var now = Stopwatch.GetTimestamp();
        var seconds = Stopwatch.GetElapsedTime(previousAt, now).TotalSeconds;
        var isComparable = previousAdapter == adapter.Id && seconds > 0;
        var rate = new NetworkRate(
            adapter.Name,
            isComparable ? Math.Max(0, statistics.BytesReceived - previousReceived) / seconds : 0,
            isComparable ? Math.Max(0, statistics.BytesSent - previousSent) / seconds : 0);

        previousAdapter = adapter.Id;
        previousReceived = statistics.BytesReceived;
        previousSent = statistics.BytesSent;
        previousAt = now;
        return rate;
    }
}
