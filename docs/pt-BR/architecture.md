# Arquitetura

[English](../en/architecture.md)

Clean Architecture em quatro camadas. Dentro de cada uma, a pasta é o contexto, com o mesmo nome em todas.

## Camadas

```mermaid
flowchart TD
    Desktop["<b>AuraDock.Desktop</b><br/>telas WPF e composição"] --> UseCases
    Desktop -. "só Composition e App.xaml.cs" .-> Infrastructure
    Infrastructure["<b>AuraDock.Infrastructure</b><br/>Windows, registro, arquivos, JSON"] --> UseCases
    UseCases["<b>AuraDock.UseCases</b><br/>casos de uso e contratos"] --> Domain["<b>AuraDock.Domain</b><br/>regras puras: tema, posições, tela do terminal"]
```

| Camada | Tem | Não pode ter |
|---|---|---|
| `Domain` | Valores e cálculos | Nada do Windows, de arquivos ou de telas |
| `UseCases` | O que o app faz, e as interfaces de que precisa | Windows, WPF |
| `Infrastructure` | A implementação dessas interfaces | Telas |
| `Desktop` | Janelas, controles e controllers | Uso direto de `Infrastructure`, fora da composição |

`Domain` e `UseCases` rodam em qualquer sistema, e por isso os testes deles também.

## Contextos

| Contexto | Assunto |
|---|---|
| `Docking`, `TopBar`, `Tray`, `Launcher` | Dock, barra superior, ícones da bandeja, menu de apps e busca |
| `Windowing` | Janelas dos apps: header, encaixe, animação, miniaturas, Atividades |
| `DesktopArea`, `Wallpapers` | Área de trabalho, widgets e papel de parede |
| `Files`, `Storage` | Gerenciador de arquivos, Lixeira, análise e limpeza |
| `Terminal`, `Tasks` | Terminal e gerenciador de tarefas |
| `Notifications`, `Media`, `Focus`, `Calendars` | Notificações, Não perturbe, música, temporizador e calendário |
| `Theming`, `Icons`, `Shortcuts` | Tema, estilos, tratamento dos ícones e teclado |
| `Computer/*` | O que se ajusta no Windows: tela, som, rede, energia, contas |
| `AppUpdates` | Versões novas do próprio Aura Dock |
| `Languages` | Idioma da interface: quais existem, a escolha e os dicionários |
| `Common` | O que serve a mais de um contexto |

`Infrastructure/Native` tem as declarações das funções do Windows, um arquivo por biblioteca.

## Como um clique vira ação

Mudar o volume nas configurações:

```mermaid
sequenceDiagram
    actor Pessoa
    participant SoundPage as SoundPage (Desktop)
    participant Port as IVolumeControl (UseCases)
    participant Volume as VolumeControl (Infrastructure)
    participant Windows
    Pessoa->>SoundPage: arrasta o controle
    SoundPage->>Port: SetLevel
    Port->>Volume: implementado por
    Volume->>Windows: Core Audio
```

A página só conhece a interface. Quem escolhe a implementação é o `PreferencesModule`, em `Desktop/Composition`.

## Onde está o código comum

| Para | Use |
|---|---|
| Ler e gravar JSON na pasta de configuração | `JsonStore` |
| Ler e gravar no registro | `UserRegistry`, `MachineRegistry` |
| Mostrar um texto no idioma em uso | `T("…")`, do `Translator` |
| Avisar o Windows que algo mudou | `SettingsBroadcast` |
| Rodar um programa do Windows ou pedir administrador | `SystemProgram`, `Elevation` |
| Confirmar, escolher um arquivo ou pedir um texto | `Confirmation`, `FilePicker`, `PromptWindow` |
| Mostrar espera e erro em uma linha das configurações | `RowActions` |

## Adicionar uma página nas configurações

1. Crie `Features/Preferences/<Contexto>/XPage.cs` com `IPreferencePage`.
2. Se usar mais de um serviço, junte-os em `XServices.cs`, na mesma pasta.
3. Inclua o serviço em `PreferenceServices` e crie-o em `PreferencesModule`.
4. Coloque a página na lista de `PreferenceCatalog`. A ordem ali é a ordem na tela.

## O que ainda precisa melhorar

- O `Translator` é um acesso global, como a cultura atual do .NET. Veja o [ADR 0008](adr/0008-texts-in-english-with-dictionaries.md).
- `TerminalPane`, `ShellController` e `FilesViewModel` fazem coisas demais e devem ser divididos.
- `WindowPlatform` é um acesso global. Foi aceito porque as janelas são criadas em muitos lugares. Veja o [ADR 0003](adr/0003-organized-by-context.md).
