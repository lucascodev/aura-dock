# Como contribuir

[English](CONTRIBUTING.md)

Issues, commits e pull requests podem ser em inglês ou português.

## Antes de começar

- **Correção pequena**: abra o pull request direto.
- **Recurso novo ou mudança de comportamento**: abra uma issue antes, para ninguém trabalhar em algo que não será aceito.
- **Problema de segurança**: não abra uma issue. Veja o [SECURITY.pt-BR.md](SECURITY.pt-BR.md).

## Preparar o projeto

Siga [Desenvolvimento](docs/pt-BR/development.md). Em resumo:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
powershell -ExecutionPolicy Bypass -File .\tools\test.ps1
```

## Regras do código

1. Nomes, comentários e textos da tela em inglês. Cada texto vai dentro de `T("…")`, e o português dele no `pt-BR.json`. Veja [Textos da tela](docs/pt-BR/development.md#textos-da-tela).
2. Um tipo por arquivo, e o namespace é o caminho da pasta.
3. As telas não usam `AuraDock.Infrastructure`. A compilação falha se usarem.
4. Comentário explica o porquê, nunca o quê.
5. Nenhum pacote de terceiros no app. Veja o [ADR 0001](docs/pt-BR/adr/0001-csharp-wpf-no-dependencies.md).
6. Texto que vem de fora é suspeito: nome de arquivo, saída do terminal, nome de rede. Veja o [ADR 0004](docs/pt-BR/adr/0004-security-model.md).

Onde cada coisa fica está em [Arquitetura](docs/pt-BR/architecture.md).

## Branches

- A `develop` tem o que vai na próxima versão. Crie seu branch a partir dela e abra o pull request para ela.
- A `main` tem o que foi lançado. Ela só recebe a `develop`, quando uma versão está pronta.

## Commits

Siga o [Conventional Commits](https://www.conventionalcommits.org/pt-br). O tipo é sempre em inglês. A descrição pode ser em inglês ou português, mas em um só deles por commit.

```text
feat(terminal): split a tab into two panes
fix(files): mantém a seleção depois de renomear
```

| Tipo | Quando |
|---|---|
| `feat` | Algo novo para quem usa |
| `fix` | Algo que estava errado |
| `refactor` | O código mudou e o comportamento não |
| `perf` | Ficou mais rápido ou mais leve |
| `test`, `docs`, `build`, `ci`, `chore` | Testes, documentos, construção, automação e o resto |

O escopo é o nome do contexto: `files`, `terminal`, `windowing`, `docking`, `theming`, `computer`. Quando a mudança quebra algo que funcionava, ponha `!` depois do tipo e explique no commit.

## Pull requests

- Um assunto em cada.
- `tools/test.ps1` passa, e regras novas têm testes.
- A documentação muda nos dois idiomas. Se você só sabe um, escreva nele e avise. Alguém ajuda com o outro.
- Conte como testou, com a versão do Windows e as telas. Boa parte do app só se confere olhando.
- O que as pessoas vão notar entra na lista de mudanças.

Não copie logos, ícones, fontes, imagens nem código do macOS, do GNOME, do KDE, do Windows ou de outro produto. Se usar algo de outra pessoa, a licença precisa permitir, e isso entra em [Avisos](NOTICE.pt-BR.md).

Ao contribuir, você concorda que o seu código segue a [licença MIT](LICENSE) do projeto.
