using AuraDock.UseCases.Computer.Machine;
using AuraDock.UseCases.Shell;

namespace AuraDock.Tests.Shell;

public sealed class ProblemReportTests
{
    private static readonly MachineInformation Machine = new("PC-DA-MARIA", "Model", "Processor X", 8, 0, ["Graphics Y"], "Windows 11 Pro", "25H2", TimeSpan.Zero, []);

    private readonly string report = ProblemReport.Create("0.1.0", "10.0.1", "1920x1080, 100%", Machine);

    [Fact]
    public void HasTheVersions()
    {
        Assert.True(report.Contains("Aura Dock: 0.1.0"));
        Assert.True(report.Contains("Windows 11 Pro, 25H2"));
    }

    // People paste this in a public page.
    [Fact]
    public void DoesNotIdentifyThePerson() => Assert.False(report.Contains("MARIA"));
}
