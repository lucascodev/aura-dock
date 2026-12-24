using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Developer;

namespace AuraDock.Desktop.Features.Preferences.Developer;

internal sealed class DeveloperRows(IDeveloperOptions developer)
{
    public IReadOnlyList<PreferenceRow> Create() =>
    [
        CreateSwitch("Modo de desenvolvedor", DeveloperOption.DeveloperMode, "Instala apps em teste e cria links simbólicos sem administrador. Exige administrador para mudar."),
        CreateSwitch("Caminhos com mais de 260 caracteres", DeveloperOption.LongPaths, "Evita erros em node_modules muito fundos. Exige administrador para mudar."),
        CreateSwitch("Comando sudo", DeveloperOption.Sudo, "Roda um comando como administrador na mesma janela do terminal. Exige administrador para mudar."),
        CreateSwitch("Rodar scripts .ps1 deste PC", DeveloperOption.LocalScripts, "No Windows PowerShell, para o seu usuário. Os baixados da internet ainda precisam de assinatura."),
        ActionRow.Open("Variáveis de ambiente", developer.OpenEnvironmentVariables, "PATH e outras, na janela do Windows.")
    ];

    private SwitchRow CreateSwitch(string label, DeveloperOption option, string note) => new(label, () => Task.Run(() => developer.Get(option)), value => developer.SetAsync(option, value), note);
}
