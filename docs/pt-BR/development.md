# Desenvolvimento

[English](../en/development.md)

## Preparar o PC

- Windows 11, 64 bits
- [SDK do .NET 10](https://dotnet.microsoft.com/download). O `global.json` aceita qualquer versão 10.0
- Visual Studio 2026, Rider ou VS Code, se quiser um editor. Abra o `AuraDock.slnx`

A primeira compilação baixa a referência do Windows SDK e precisa de internet.

## Comandos

Rode na pasta do projeto. Se o PowerShell bloquear scripts, ponha `powershell -ExecutionPolicy Bypass -File` antes do caminho.

| Comando | O que faz |
|---|---|
| `.\build.ps1` | Fecha a versão aberta, compila em `app\` e abre |
| `.\tools\test.ps1` | Roda todos os testes |
| `.\tools\test.ps1 -Filter Snap` | Roda os testes com esse texto no nome |
| `.\tools\check-docs.ps1` | Confere os links, e se todo documento existe nos dois idiomas |
| `.\tools\check-windows.ps1` | Grava a ordem das janelas abertas em `config\janelas.txt`, para investigar uma janela no lugar errado |
| `.\tools\package.ps1` | Cria o zip e o instalador de uma versão em `dist\`. O instalador precisa do [Inno Setup 6](https://jrsoftware.org/isdl.php), e `-SkipInstaller` deixa ele de fora |
| `.\tools\test-installer.ps1` | Instala, atualiza e remove o Aura Dock de verdade. É para o CI |

## Pastas

| Pasta | O que tem | No Git |
|---|---|---|
| `src` | As quatro camadas | Sim |
| `tests` | Testes e o executor deles | Sim |
| `docs` | Documentos em `en` e `pt-BR` | Sim |
| `tools` | Scripts | Sim |
| `installer` | Script do instalador | Sim |
| `assets/brand` | Símbolo, logo, ícone e banners | Sim |
| `wallpapers` | Papéis de parede do projeto | Sim |
| `app`, `dist` | O que os scripts compilam | Não |
| `config` | Suas configurações, histórico e registro | Não, é pessoal |

Crie uma pasta `config` vazia para separar as configurações de desenvolvimento das que ficam em `%APPDATA%\Aura Dock`.

## Achar um problema

1. Veja o fim do `auradock.log`, na pasta de configuração. As falhas da interface vão para lá com a linha do código.
2. Se a tela travar, rode `.\app\AuraDock.exe --quit`. Se não adiantar, encerre o `AuraDock.exe` e rode `Stop-Process -Name explorer -Force`.
3. Para depurar, feche a versão aberta e inicie o `AuraDock.Desktop` no editor. Parar o depurador pula o fechamento normal, então a barra do Windows pode ficar escondida até a próxima vez que o app fechar.

## Armadilhas

- **Estruturas do Windows.** Um tamanho errado falha sem motivo claro. Inclua as novas em `StructureSizeTests`.
- **Nomes de pasta.** `System`, `Dock`, `Windows` e `Fonts` escondem tipos do WPF com o mesmo nome.
- **`System.IO`.** O projeto `Desktop` não o inclui sozinho.
- **Foco.** O dock e a barra nunca podem tirá-lo do app em uso.
