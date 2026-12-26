# Requisitos

[English](../en/requirements.md)

O que o Aura Dock precisa fazer. Um pull request que muda um destes itens muda esta página também.

## Para quem é

Quem usa o Windows 11 e prefere o jeito do macOS, do GNOME ou do KDE, sem instalar várias ferramentas separadas nem mexer em arquivos do sistema.

## O que ele faz

| Código | Requisito |
|---|---|
| F01 | Mostrar apps fixados e abertos em um dock, e abrir, alternar e fechar cada um |
| F02 | Mostrar uma barra superior com menus dos apps, ícones da bandeja, relógio e estado do PC |
| F03 | Achar e abrir qualquer app instalado digitando parte do nome, com ou sem acento |
| F04 | Responder aos atalhos do Windows, do macOS, do GNOME ou do KDE com janelas próprias, cada um opcional |
| F05 | Dar às janelas dos outros apps os botões e o header do estilo escolhido |
| F06 | Encaixar janelas nos lados e ajustar as vizinhas juntas |
| F07 | Mostrar todas as janelas abertas de uma vez, para escolher |
| F08 | Navegar, copiar, mover, renomear, compactar, extrair e excluir arquivos, em discos, rede e WSL |
| F09 | Abrir PowerShell, Prompt de Comando, Git Bash e WSL em um terminal com abas |
| F10 | Mostrar e encerrar os programas em execução |
| F11 | Mudar as configurações do PC que o Windows deixa outros programas mudarem |
| F12 | Mostrar e limpar as notificações do Windows, e ligar e desligar o Não perturbe |
| F13 | Trocar entre os estilos macOS, GNOME e KDE sem fechar, mantendo os ajustes de cada um |
| F14 | Mudar o visual e desfazer cada mudança |
| F15 | Procurar versão nova, instalar quando confirmado e abrir de novo |
| F16 | Mostrar a interface no idioma do Windows, ou em outro que a pessoa escolher |
| F17 | Mostrar o progresso das transferências de arquivos do Windows, e pausar ou cancelar |

## Com que qualidade

| Código | Qualidade | Como se confere |
|---|---|---|
| Q01 | **Reversível.** Fechar, mesmo por erro, traz de volta a barra, os ícones e os headers | À mão, antes de cada versão |
| Q02 | **Sem administrador.** Roda como usuário comum, e o Windows confirma cada ação que pede mais | O app se recusa a abrir como administrador |
| Q03 | **Privado.** Não há telemetria, e a internet só é usada para procurar versão nova, quando a pessoa pede | `UpdateNoticeTests` e revisão do código |
| Q04 | **Sem pacotes de terceiros** no app | `nuget.config` e revisão |
| Q05 | **Resistente.** Uma falha em uma parte não fecha o app, a não ser que se repita | `FailureToleranceTests` |
| Q06 | **Arquivos seguros.** Um arquivo de configuração com erro nunca impede de abrir | `JsonThemeRepositoryTests` |
| Q07 | **Leve.** Trabalho demorado acontece fora da interface, que nunca espera disco ou rede | Revisão e uso |
| Q08 | **Local.** Datas, horas e números seguem a região escolhida no Windows | `DisplayFormatsTests` |
| Q09 | **Dividido.** As regras não dependem do Windows, e as telas não o acessam direto | A compilação falha |
| Q10 | **Traduzido.** Todo texto da tela existe em todos os idiomas | `TranslationTests` |

## O que ele não faz

- Trocar arquivos, serviços ou o Explorador do Windows.
- Cuidar de senhas, PIN, criptografia ou ativação.
- Rodar no Windows 10 ou no Linux. A parte do Linux é só o visual.
