using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Graphics;

namespace AuraDock.Desktop.Features.Preferences.Games;

internal sealed class GraphicsRows(IGraphicsOptions graphics, Window owner)
{
    private static readonly (string Text, GraphicsChoice Choice)[] Choices =
        [("O Windows decide", GraphicsChoice.Automatic), ("Economia", GraphicsChoice.PowerSaving), ("Desempenho", GraphicsChoice.Performance)];

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("Placa de vídeo por app"),
        new LiveRows("Placa de vídeo por app", ReadAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var apps = await Task.Run(graphics.GetApps);
        var rows = new List<PreferenceRow>();
        foreach (var app in apps)
        {
            rows.Add(new ChoiceRow(app.Name, () => CreateChoices(app.Path), app.Path));
            rows.Add(new ActionRow($"Tirar {app.Name} da lista", "Tirar", async () =>
            {
                await Task.Run(() => graphics.RemoveApp(app.Path));
                refresh();
            }));
        }
        rows.Add(new ActionRow("Adicionar app", "Escolher", () => AddAsync(refresh), "Só muda algo em PCs com mais de uma placa de vídeo. Vale depois de reabrir o app."));
        return rows;
    }

    private List<ChoiceItem> CreateChoices(string path)
    {
        var current = graphics.GetApps().FirstOrDefault(app => app.Path == path)?.Choice ?? GraphicsChoice.Automatic;
        return Choices.Select(option => new ChoiceItem(option.Text, option.Choice == current, () => Task.Run(() => graphics.SetApp(path, option.Choice)))).ToList();
    }

    private async Task AddAsync(Action refresh)
    {
        if (FilePicker.ChooseProgram(owner, "Escolher programa") is not { } program) return;
        await Task.Run(() => graphics.SetApp(program, GraphicsChoice.Performance));
        refresh();
    }
}
