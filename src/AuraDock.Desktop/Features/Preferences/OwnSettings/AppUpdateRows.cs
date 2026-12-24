using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed class AppUpdateRows(AppUpdateServices services, PageContext page)
{
    private bool hasSearched;
    private AppRelease? newer;
    private string? failure;

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("Atualização"),
        new LiveRows("Procurar versão nova", refresh => Task.FromResult(CreateRows(refresh)))
    ];

    private IReadOnlyList<PreferenceRow> CreateRows(Action refresh)
    {
        var rows = new List<PreferenceRow>();
        if (newer is not null)
        {
            rows.Add(CreateUpdate(newer, refresh));
            rows.Add(ActionRow.Open("O que mudou", () => page.System.OpenAddress(newer.Page)));
        }
        else
        {
            rows.Add(new ActionRow("Procurar versão nova", "Procurar", () => SearchAsync(refresh), "Consulta a página do projeto no GitHub."));
        }
        if (failure is not null) rows.Add(new InformationRow("Não deu certo", failure));
        else if (hasSearched && newer is null) rows.Add(new InformationRow("Você já tem a versão mais nova", ""));
        rows.Add(SwitchRow.Create("Avisar quando houver versão nova", () => services.Notice.IsOn, value => services.Notice.IsOn = value, "Consulta o GitHub uma vez por dia. Nada é instalado sem você pedir."));
        return rows;
    }

    private ActionRow CreateUpdate(AppRelease release, Action refresh)
    {
        var label = $"Versão {release.Version} disponível";
        return release.Installer is { } installer && services.Installer.CanInstall
            ? new ActionRow(label, "Atualizar", () => InstallAsync(release, installer, refresh), "Suas configurações são mantidas.")
            : new ActionRow(label, "Baixar ↗", () => RowActions.Run(() => page.System.OpenAddress(release.Page)), "Baixe na página do projeto.");
    }

    private Task SearchAsync(Action refresh) => TryAsync(async () =>
    {
        newer = await services.Search.FindNewerAsync();
        hasSearched = true;
    }, refresh);

    private async Task InstallAsync(AppRelease release, ReleaseFile installer, Action refresh)
    {
        var question = $"O Aura Dock vai baixar a versão {release.Version}, fechar e abrir de novo. O que estiver aberto no terminal dele será encerrado.\n\nAtualizar agora?";
        if (!Confirmation.Ask(page.Owner, question, "Aura Dock")) return;
        await TryAsync(() => services.Installer.InstallAsync(installer), refresh);
    }

    // The usual message of this window blames Windows, which has nothing to do with this.
    private async Task TryAsync(Func<Task> action, Action refresh)
    {
        failure = null;
        try
        {
            await action();
        }
        catch (UpdateFailedException exception)
        {
            failure = exception.Message;
            PreferenceGuard.Report?.Invoke($"Atualização: {exception}");
        }
        refresh();
    }
}
