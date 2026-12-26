namespace AuraDock.Infrastructure.Files.Recent;

internal sealed record KnownLink(DateTime UsedAt, string? Target);
