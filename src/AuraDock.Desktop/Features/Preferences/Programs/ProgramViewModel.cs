using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Programs;

namespace AuraDock.Desktop.Features.Preferences.Programs;

internal sealed class ProgramViewModel(InstalledProgram program)
{
    public InstalledProgram Program { get; } = program;
    public string Name => Program.Name;
    public string Detail => string.Join("  ·  ", new[] { Program.Publisher, Program.IsStoreApp ? "Microsoft Store" : "", Program.InstalledAt is { } date ? RegionalDisplay.Current.FormatDate(date.ToDateTime(TimeOnly.MinValue)) : "" }.Where(part => part.Length > 0));
    public string Size => Program.Bytes > 0 ? FileSizeFormatter.Format(Program.Bytes) : "";
}
