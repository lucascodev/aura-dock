using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Accounts;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed class AccountRows(AccountServices services, ShellTheme theme, Window owner)
{
    public PreferenceRow CreateProfile() => new ViewRow("Sua foto e seu nome", () => new ProfileView(services.Accounts, theme, owner));

    public PreferenceRow CreateSecurity() => new LiveRows("PIN, senha e conta de trabalho", ReadSecurityAsync);

    public IReadOnlyList<PreferenceRow> CreateLists() =>
    [
        new HeadingRow("Outros usuários deste PC"),
        new LiveRows("Outros usuários deste PC", ReadOthersAsync, "", "Lendo usuários…"),
        new HeadingRow("Senhas e acessos salvos"),
        new LiveRows("Senhas e acessos salvos", ReadCredentialsAsync, "", "Lendo acessos…")
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadSecurityAsync(Action refresh)
    {
        var profile = await services.Accounts.GetCurrentAsync();
        var rows = new List<PreferenceRow> { new InformationRow("PIN do Windows Hello", profile.HasPin ? "Configurado" : "Não configurado") };
        if (!profile.IsMicrosoftAccount) rows.Add(new InformationRow("Senha trocada há", profile.PasswordDays == 1 ? "1 dia" : $"{profile.PasswordDays} dias"));
        rows.Add(new InformationRow("Conta de trabalho ou escola", profile.Workplace.Length > 0 ? profile.Workplace : "Este PC não está em um domínio"));
        return rows;
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadOthersAsync(Action refresh)
    {
        var others = await Task.Run(services.Accounts.GetOthers);
        var rows = new List<PreferenceRow>();
        if (others.Count == 0) rows.Add(new InformationRow("Só você usa este PC", ""));
        foreach (var account in others)
        {
            var name = account.FullName.Length > 0 ? account.FullName : account.Name;
            rows.Add(new SwitchRow(name, () => Task.FromResult<bool?>(services.Accounts.GetOthers().FirstOrDefault(other => other.Name == account.Name)?.IsEnabled), value => services.Accounts.SetEnabledAsync(account.Name, value), Describe(account)));
            rows.Add(new ActionRow($"Remover {name}", "Remover", () => RemoveAsync(account, name, refresh), "Exige administrador."));
        }
        rows.Add(new ActionRow("Adicionar usuário", "Adicionar", () => AddAsync(refresh), "Conta local e sem privilégio de administrador. A senha é escolhida no primeiro acesso, e até lá a conta fica sem senha."));
        return rows;
    }

    private static string Describe(OtherAccount account)
    {
        var kind = account.IsAdministrator ? "Administrador" : "Usuário padrão";
        return account.LastLogon is { } moment ? $"{kind}, entrou em {RegionalDisplay.Current.FormatMoment(moment)}" : $"{kind}, ainda não entrou";
    }

    private async Task AddAsync(Action refresh)
    {
        var prompt = new TextPromptWindow("Adicionar usuário", "", theme, "Nome do usuário") { Owner = owner };
        if (prompt.ShowDialog() != true) return;
        await services.Accounts.AddAsync(prompt.Value);
        refresh();
    }

    private async Task RemoveAsync(OtherAccount account, string name, Action refresh)
    {
        var question = $"Remover {name} deste PC?\n\nA conta deixa de existir. Os arquivos dela ficam na pasta Usuários, até alguém apagar.";
        if (!Confirmation.Ask(owner, question, "Remover usuário", true)) return;
        await services.Accounts.RemoveAsync(account.Name);
        refresh();
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadCredentialsAsync(Action refresh)
    {
        var credentials = await Task.Run(services.Credentials.GetAll);
        return credentials.Count == 0
            ? [new InformationRow("Nada salvo", "")]
            : credentials.Select(credential => (PreferenceRow)new ActionRow(credential.Name, "Remover", () => RemoveAsync(credential, refresh), Describe(credential))).ToList();
    }

    private static string Describe(SavedCredential credential)
    {
        var date = $"salvo em {RegionalDisplay.Current.FormatDate(credential.SavedAt)}";
        return credential.UserName.Length > 0 ? $"{credential.UserName}, {date}" : $"S{date[1..]}";
    }

    private async Task RemoveAsync(SavedCredential credential, Action refresh)
    {
        var question = $"Remover o acesso salvo de {credential.Name}?\n\nO app que usa este acesso vai pedir para entrar de novo.";
        if (!Confirmation.Ask(owner, question, "Remover acesso", true)) return;
        await Task.Run(() => services.Credentials.Remove(credential));
        refresh();
    }
}
