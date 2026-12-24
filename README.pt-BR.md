# Aura Dock

![Aura Dock. O Windows do seu jeito.](brand/png/banner-pt-BR.png)

[English](README.md)

Dock, barra superior, menus, painéis, gerenciador de arquivos, terminal e configurações para o Windows 11, no estilo do macOS ou do Linux (GNOME). Feito em C# e WPF, sem pacotes de terceiros.

## O que tem

- **Dock e barra superior** com menus dos apps, ícones da bandeja, ajustes rápidos, calendário e notificações
- **Menu de apps e busca**, abertos pela tecla Windows
- **Janelas** com os botões do estilo escolhido, animação de minimizar, encaixe e uma visão de tudo que está aberto
- **Arquivos, terminal, gerenciador de tarefas e lixeira** próprios
- **Configurações** de tela, som, rede, Bluetooth, energia, contas, armazenamento e outras
- **Dois estilos**, macOS e GNOME, que podem ser misturados e trocados na hora

Tudo volta ao normal quando ele fecha. Ele não troca nem altera arquivos do Windows.

## Requisitos

- Windows 11, 64 bits
- [SDK do .NET 10](https://dotnet.microsoft.com/download), só para compilar

## Compilar e abrir

Na pasta do projeto:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -CreateShortcut
```

O script fecha a versão aberta, compila em `app\`, cria um atalho na área de trabalho e abre o dock. Rode como usuário comum: o Aura Dock não abre como administrador.

Para fechar, clique com o botão direito no dock e escolha **Fechar o dock**, ou rode `.\app\AuraDock.exe --quit`.

## Documentos

| Documento | Para quem |
|---|---|
| [Guia do usuário](docs/pt-BR/user-guide.md) | Quem usa: atalhos, temas, arquivos e limites |
| [Segurança e privacidade](SECURITY.pt-BR.md) | Quem quer saber o que ele lê e guarda |
| [Como contribuir](CONTRIBUTING.pt-BR.md) | Quem quer mudar algo |
| [Documentação técnica](docs/pt-BR/README.md) | Arquitetura, requisitos, testes, versões e decisões |
| [Marca](docs/pt-BR/brand.md) | Quem vai usar o símbolo, o nome ou as cores |
| [Mudanças](CHANGELOG.pt-BR.md) | O que há de novo em cada versão |

## Licença

[MIT](LICENSE). O Aura Dock é um projeto independente, sem ligação com a Apple, a Microsoft ou a GNOME Foundation. Os nomes dos produtos pertencem a elas.
