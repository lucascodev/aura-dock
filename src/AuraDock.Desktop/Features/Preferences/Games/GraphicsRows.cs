using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Graphics;

namespace AuraDock.Desktop.Features.Preferences.Games;

internal sealed class GraphicsRows(IGraphicsOptions graphics, Window owner)
{
    private static readonly (string Text, GraphicsChoice Choice)[] Choices =
        [(T("Windows decides"), GraphicsChoice.Automatic), (T("Power saving"), GraphicsChoice.PowerSaving), (T("Performance"), GraphicsChoice.Performance)];

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("Graphics card for each app")),
        new LiveRows(T("Graphics card for each app"), ReadAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var apps = await Task.Run(graphics.GetApps);
        var rows = new List<PreferenceRow>();
        foreach (var app in apps)
        {
            rows.Add(new ChoiceRow(app.Name, () => CreateChoices(app.Path), app.Path));
            rows.Add(new ActionRow(T($"Take {app.Name} off the list"), T("Take off"), async () =>
            {
                await Task.Run(() => graphics.RemoveApp(app.Path));
                refresh();
            }));
        }
        rows.Add(new ActionRow(T("Add app"), T("Choose"), () => AddAsync(refresh), T("Only changes something on PCs with more than one graphics card. Takes effect after reopening the app.")));
        return rows;
    }

    private List<ChoiceItem> CreateChoices(string path)
    {
        var current = graphics.GetApps().FirstOrDefault(app => app.Path == path)?.Choice ?? GraphicsChoice.Automatic;
        return Choices.Select(option => new ChoiceItem(option.Text, option.Choice == current, () => Task.Run(() => graphics.SetApp(path, option.Choice)))).ToList();
    }

    private async Task AddAsync(Action refresh)
    {
        if (FilePicker.ChooseProgram(owner, T("Choose program")) is not { } program) return;
        await Task.Run(() => graphics.SetApp(program, GraphicsChoice.Performance));
        refresh();
    }
}
