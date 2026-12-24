using System.Collections;

namespace AuraDock.Testing;

// The same names and order of xUnit, so that changing to it means changing one line of each project.
public static class Assert
{
    public static void True(bool condition) => Check(condition, "Expected true.");

    public static void False(bool condition) => Check(!condition, "Expected false.");

    public static void Null(object? value) => Check(value is null, $"Expected null, got {Describe(value)}.");

    public static void NotNull(object? value) => Check(value is not null, "Expected a value, got null.");

    public static void Same(object? expected, object? actual) => Check(ReferenceEquals(expected, actual), "Expected the same object.");

    public static void Equal<T>(T expected, T actual) => Check(AreEqual(expected, actual), $"Expected {Describe(expected)}, got {Describe(actual)}.");

    public static void Equal(double expected, double actual, int precision) =>
        Check(Math.Round(expected, precision) == Math.Round(actual, precision), $"Expected {expected}, got {actual}.");

    public static void Empty(IEnumerable values) => Check(!values.Cast<object?>().Any(), $"Expected nothing, got {Describe(values)}.");

    public static T Single<T>(IEnumerable<T> values)
    {
        var all = values.ToList();
        Check(all.Count == 1, $"Expected one item, got {all.Count}.");
        return all[0];
    }

    public static void Contains<T>(T expected, IEnumerable<T> values) => Check(values.Contains(expected), $"{Describe(expected)} is missing.");

    public static void DoesNotContain<T>(T unexpected, IEnumerable<T> values) => Check(!values.Contains(unexpected), $"{Describe(unexpected)} should not be there.");

    public static void All<T>(IEnumerable<T> values, Action<T> check)
    {
        foreach (var value in values) check(value);
    }

    // Lists are equal when their items are, whatever the type of each list.
    private static bool AreEqual(object? expected, object? actual) =>
        Equals(expected, actual) || (expected is IEnumerable first and not string && actual is IEnumerable second and not string && first.Cast<object?>().SequenceEqual(second.Cast<object?>()));

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new AssertionException(message);
    }

    private static string Describe(object? value) => value switch
    {
        null => "null",
        string text => $"\"{text}\"",
        IEnumerable values => $"[{string.Join(", ", values.Cast<object?>().Select(Describe))}]",
        _ => value.ToString() ?? ""
    };
}
