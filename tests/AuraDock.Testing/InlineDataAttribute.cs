namespace AuraDock.Testing;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class InlineDataAttribute(params object?[]? values) : Attribute
{
    // A single null arrives as no array at all.
    public object?[] Values { get; } = values ?? [null];
}
