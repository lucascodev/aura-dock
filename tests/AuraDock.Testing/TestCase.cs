using System.Reflection;

namespace AuraDock.Testing;

internal sealed record TestCase(MethodInfo Method, object?[] Arguments)
{
    public string Name
    {
        get
        {
            var name = $"{Method.DeclaringType!.Name}.{Method.Name}";
            return Arguments.Length == 0 ? name : $"{name}({string.Join(", ", Arguments.Select(argument => argument ?? "null"))})";
        }
    }

    public static IEnumerable<TestCase> Find(Assembly assembly) => assembly.GetTypes()
        .Where(type => type is { IsClass: true, IsAbstract: false })
        .OrderBy(type => type.FullName, StringComparer.Ordinal)
        .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
        .SelectMany(Create);

    // Each test gets its own object, so none depends on what another one left behind.
    public async Task RunAsync()
    {
        var instance = Activator.CreateInstance(Method.DeclaringType!)!;
        try
        {
            if (Method.Invoke(instance, BindingFlags.DoNotWrapExceptions, null, Arguments, null) is Task task) await task;
        }
        finally
        {
            (instance as IDisposable)?.Dispose();
        }
    }

    private static IEnumerable<TestCase> Create(MethodInfo method) => method.GetCustomAttribute<FactAttribute>() switch
    {
        null => [],
        TheoryAttribute => method.GetCustomAttributes<InlineDataAttribute>().Select(data => new TestCase(method, data.Values)),
        _ => [new TestCase(method, [])]
    };
}
