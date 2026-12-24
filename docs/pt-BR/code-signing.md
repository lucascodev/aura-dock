# Política de assinatura de código

[English](../en/code-signing.md)

**As releases ainda não são assinadas.** O projeto vai pedir um certificado gratuito à SignPath Foundation. Se for aceito, isto valerá para as versões assinadas:

> Assinatura de código gratuita fornecida por [SignPath.io](https://about.signpath.io), certificado da [SignPath Foundation](https://signpath.org).

O Windows mostrará a SignPath Foundation como fornecedor, porque o certificado é dela.

## Quem faz o quê

| Papel | Quem | O que faz |
|---|---|---|
| Autor | [lucascodev](https://github.com/lucascodev) | Muda o código |
| Revisor | [lucascodev](https://github.com/lucascodev) | Revisa todo pull request de outra pessoa antes de ser juntado |
| Aprovador | [lucascodev](https://github.com/lucascodev) | Aprova à mão a assinatura de cada release |

Quem tem um desses papéis precisa usar verificação em duas etapas no GitHub e na SignPath.

## O que é assinado

- Só o programa e o instalador do Aura Dock, feitos do código [deste repositório](https://github.com/lucascodev/aura-dock).
- Só arquivos feitos pelo GitHub Actions, no [workflow Release](../../.github/workflows/release.yml), a partir de uma tag `v*`, que não pode ser movida nem apagada. Nada feito no computador de uma pessoa é assinado.
- Os arquivos do .NET que vão junto são feitos pela Microsoft e não são assinados de novo. As licenças deles estão na pasta `licenses` do download.

## Privacidade

Este programa não transfere nenhuma informação para outros sistemas em rede, a não ser que o usuário ou quem o instala ou opera peça isso de forma específica.

A busca por versão nova consulta o GitHub, e só quando você clica ou liga o aviso diário. O que o app lê e guarda está em [Segurança](../../SECURITY.pt-BR.md), e o que o GitHub faz com a consulta está na [declaração de privacidade](https://docs.github.com/pt/site-policy/privacy-policies/github-general-privacy-statement) dele.

## O que ele muda no Windows

Enquanto está aberto, o Aura Dock esconde a barra de tarefas e os ícones da área de trabalho, e desenha o próprio header sobre os outros apps. Ao fechar, eles voltam. O que você muda no Windows pelas **Configurações** fica como você deixou. Como remover está no [Guia do usuário](user-guide.md#instalar-e-remover).

## Conferir um arquivo

Toda release traz o SHA-256 dos arquivos e uma prova de que o GitHub os fez a partir deste código:

```powershell
gh attestation verify AuraDock-0.1.0-win-x64-setup.exe --repo lucascodev/aura-dock
```

## Relatar um problema

Se um arquivo assinado parecer errado ou perigoso, use **Security > Report a vulnerability** neste repositório e avise a SignPath em support@signpath.io.
