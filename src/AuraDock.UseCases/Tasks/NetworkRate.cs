namespace AuraDock.UseCases.Tasks;

public sealed record NetworkRate(string Adapter, double ReceivedPerSecond, double SentPerSecond);
