# Aura Dock

![Aura Dock. O Windows do seu jeito.](assets/brand/png/banner-pt-BR.png)

[![Versão](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2Flucascodev%2Faura-dock%2Fmain%2FDirectory.Build.props&query=%2F%2FVersion&style=flat-square&color=2563EB&label=vers%C3%A3o)](CHANGELOG.pt-BR.md)
[![CI](https://img.shields.io/github/actions/workflow/status/lucascodev/aura-dock/ci.yml?branch=main&style=flat-square&label=CI)](https://github.com/lucascodev/aura-dock/actions/workflows/ci.yml)
[![Licença: MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-2563EB?style=flat-square)](LICENSE)
![Windows 11](https://img.shields.io/badge/Windows-11-0078D4?style=flat-square)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download)
[![Estrelas](https://img.shields.io/github/stars/lucascodev/aura-dock?style=flat-square&logo=github&label=estrelas&color=F5C518)](https://github.com/lucascodev/aura-dock/stargazers)
[![Apoie](https://img.shields.io/badge/apoie-GitHub_Sponsors-EA4AAA?style=flat-square&logo=githubsponsors&logoColor=white)](https://github.com/sponsors/lucascodev)

[English](README.md)

Dock, barra superior, menus, painéis, gerenciador de arquivos, terminal e configurações para o Windows 11, no estilo do macOS ou do Linux® (GNOME e KDE). Feito em C# e WPF, sem pacotes de terceiros.

> A interface e os documentos estão em português do Brasil e em inglês. O Aura Dock abre no idioma do Windows, e você pode escolher o outro nas configurações.

![Aura Dock abrindo o terminal, buscando apps, trocando o papel de parede e mudando do estilo macOS para o GNOME](assets/demo/aura-dock-pt-BR.gif)

O mesmo passeio no estilo GNOME, também no Windows:

![Aura Dock no estilo GNOME, abrindo o terminal, os apps, os ajustes rápidos e os papéis de parede](assets/demo/aura-dock-gnome-pt-BR.gif)

E no estilo KDE:

![Aura Dock no estilo KDE, com um painel único embaixo, abrindo o terminal, os apps, os ajustes rápidos e os papéis de parede](assets/demo/aura-dock-kde-pt-BR.gif)

*Gravado na [demonstração do navegador](https://lucascodev.github.io/aura-dock/pt-BR/), onde você pode testar antes de instalar.*

## O que tem

- **Dock e barra superior** com menus dos apps, ícones da bandeja, ajustes rápidos, calendário e notificações
- **Menu de apps e busca**, abertos pela tecla Windows
- **Janelas** com os botões do estilo escolhido, animação de minimizar, encaixe e uma visão de tudo que está aberto
- **Arquivos, terminal, gerenciador de tarefas e lixeira** próprios
- **Configurações** de tela, som, rede, Bluetooth, energia, contas, armazenamento e outras
- **Três estilos**, macOS, GNOME e KDE, que podem ser misturados e trocados na hora

Tudo volta ao normal quando ele fecha. Ele não troca nem altera arquivos do Windows.

## Por que o Aura Dock

Testei muitos plugins e temas para deixar o Windows do jeito que eu queria. Sempre havia algum problema, e pouco dava para ajustar. Então criei o meu.

- **Um app no lugar de vários.** O dock, a barra superior, o gerenciador de arquivos, o terminal e as configurações têm o mesmo visual e o mesmo tema.
- **Três estilos.** Troque entre macOS, GNOME e KDE na hora. Cada um tem o visual, os atalhos e o mouse do sistema dele, e lembra os próprios ajustes.
- **Reversível.** Ao fechar, a barra de tarefas, os ícones e os cabeçalhos do Windows voltam. Nenhum arquivo do sistema é alterado.
- **Privado.** Sem telemetria. Ele só usa a internet para procurar uma versão nova, quando você pede ou liga o aviso diário.
- **Leve.** Cerca de 0,3% de CPU e 270 MB de memória, medidos em um minuto de uso normal no meu desktop.

## Instalar

1. Baixe o arquivo que termina em `setup.exe` na [última versão](https://github.com/lucascodev/aura-dock/releases/latest). Precisa do Windows 11, 64 bits.
2. Abra e escolha o idioma do instalador. Ele não pede administrador, e o .NET já vem junto.
3. Se o Windows mostrar um aviso azul, escolha **Mais informações** > **Executar assim mesmo**. Ele aparece porque o programa ainda não é assinado. Em [Versões](docs/pt-BR/releasing.md#assinatura) está como confirmar que o arquivo foi compilado a partir deste código.

Para fechar, clique com o botão direito no dock e escolha **Fechar o dock**. Como atualizar e remover está no [Guia do usuário](docs/pt-BR/user-guide.md#instalar-e-remover), e o que há de novo em cada versão está em [Mudanças](CHANGELOG.pt-BR.md).

## Compilar você mesmo

Precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download). Na pasta do projeto:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -CreateShortcut
```

O script fecha a versão aberta, compila em `app\`, cria um atalho na área de trabalho e abre o dock. Rode como usuário comum: o Aura Dock não abre como administrador.

Para fechar essa versão por comando, rode `.\app\AuraDock.exe --quit`.

## Documentos

| Documento | Para quem |
|---|---|
| [Guia do usuário](docs/pt-BR/user-guide.md) | Quem usa: atalhos, temas, arquivos e limites |
| [Segurança e privacidade](SECURITY.pt-BR.md) | Quem quer saber o que ele lê e guarda |
| [Como contribuir](CONTRIBUTING.pt-BR.md) | Quem quer mudar algo |
| [Documentação técnica](docs/pt-BR/README.md) | Arquitetura, requisitos, testes, versões e decisões |
| [Marca](docs/pt-BR/brand.md) | Quem vai usar o símbolo, o nome ou as cores |
| [Avisos](NOTICE.pt-BR.md) | Marcas, inspiração e licenças |
| [Mudanças](CHANGELOG.pt-BR.md) | O que há de novo em cada versão |

## Próximos passos

O que vem a seguir, sem datas. A ordem pode mudar conforme o que as pessoas pedirem.

- [ ] Dock e barra superior em todas as telas
- [ ] Instalador assinado
- [ ] Instalar e atualizar pelo winget
- [ ] Mais idiomas
- [x] Renomear vários arquivos de uma vez

Faltou algo? [Mande uma ideia](https://github.com/lucascodev/aura-dock/issues/new/choose).

## Apoie o projeto

- Deixe uma [estrela](https://github.com/lucascodev/aura-dock). Ela ajuda outras pessoas a achar o Aura Dock.
- [Apoie o desenvolvimento](https://github.com/sponsors/lucascodev) pelo GitHub Sponsors.
- [Relate um problema ou mande uma ideia](https://github.com/lucascodev/aura-dock/issues/new/choose).

## Política de assinatura de código

As releases ainda não são assinadas. Quem as aprova, o que será assinado e como conferir um arquivo estão na [Política de assinatura de código](docs/pt-BR/code-signing.md).

## Licença

[MIT](LICENSE). O Aura Dock é um projeto independente, inspirado no macOS, no GNOME e no KDE, sem ligação com a Apple, a Microsoft, a GNOME Foundation ou o KDE e.V.. As marcas e as licenças do que vem no download estão em [Avisos](NOTICE.pt-BR.md).
