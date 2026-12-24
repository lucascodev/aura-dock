using AuraDock.UseCases.Common.Text;

namespace AuraDock.UseCases.Computer.Programs;

public static class ProgramList
{
    public static IReadOnlyList<InstalledProgram> Filter(IReadOnlyList<InstalledProgram> programs, string query, ProgramSort sort)
    {
        var text = query.Trim();
        var found = programs.Where(program => text.Length == 0 || TextMatch.Contains(program.Name, text) || TextMatch.Contains(program.Publisher, text));
        return (sort switch
        {
            ProgramSort.Size => found.OrderByDescending(program => program.Bytes),
            ProgramSort.Date => found.OrderByDescending(program => program.InstalledAt ?? DateOnly.MinValue),
            _ => found.OrderBy(program => program.Name, StringComparer.CurrentCultureIgnoreCase)
        }).ToList();
    }
}
