using System.Diagnostics;
using System.Reflection;

namespace AuraDock.Testing;

public static class TestRunner
{
    // The first argument, when there is one, chooses the tests with that text in the name. Returns what the process should answer.
    public static async Task<int> RunAsync(Assembly assembly, string[] arguments)
    {
        var filter = arguments.FirstOrDefault() ?? "";
        var clock = Stopwatch.StartNew();
        var (passed, failed) = (0, 0);
        foreach (var test in TestCase.Find(assembly).Where(test => test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)))
        {
            if (await TryRunAsync(test)) passed++;
            else failed++;
        }
        Console.WriteLine($"{assembly.GetName().Name}: {passed} passed, {failed} failed, {clock.ElapsedMilliseconds} ms");
        // Finding nothing is a mistake in the filter or in the project, never a success.
        return failed == 0 && passed > 0 ? 0 : 1;
    }

    private static async Task<bool> TryRunAsync(TestCase test)
    {
        try
        {
            await test.RunAsync();
            return true;
        }
        catch (Exception exception)
        {
            Console.WriteLine($"FAILED {test.Name}\n  {(exception is AssertionException ? exception.Message : exception)}\n  {FindLine(exception)}");
            return false;
        }
    }

    private static string FindLine(Exception exception) =>
        exception.StackTrace?.Split('\n').FirstOrDefault(line => line.Contains("Tests.", StringComparison.Ordinal))?.Trim() ?? "";
}
