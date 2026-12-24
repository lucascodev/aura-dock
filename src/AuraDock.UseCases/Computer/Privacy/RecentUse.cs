namespace AuraDock.UseCases.Computer.Privacy;

// Without an end the app is using it right now.
public sealed record RecentUse(string Name, DateTime Start, DateTime? End);
