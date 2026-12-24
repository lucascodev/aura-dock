using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Domain.Files.Renaming;

namespace AuraDock.Desktop.Features.Files.Renaming;

internal sealed class RenameRow(FileItemViewModel item, PlannedRename rename)
{
    private const double ChangedOpacity = 1;
    private const double UnchangedOpacity = 0.5;

    public string Before => item.Name;
    public string After => rename.NewName.EndsWith(item.HiddenExtension, StringComparison.OrdinalIgnoreCase) ? rename.NewName[..^item.HiddenExtension.Length] : rename.NewName;
    public double Opacity => rename.HasChange ? ChangedOpacity : UnchangedOpacity;
    public bool HasProblem => rename.Problem != RenameProblem.None;

    public string Problem => rename.Problem switch
    {
        RenameProblem.InvalidName => T("This name is empty, too long or has \\ / : * ? \" < > |"),
        RenameProblem.RepeatedName => T("Another item would have the same name"),
        RenameProblem.TakenName => T("This name already exists in the folder"),
        _ => ""
    };
}
