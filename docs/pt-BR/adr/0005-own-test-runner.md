# 0005. Um executor de testes pequeno e próprio

Data: 2026-12-23. Situação: aceita.

## Contexto

O projeto não tem pacotes de terceiros, e os testes precisam de algo que os encontre e rode.

## Decisão

`tests/AuraDock.Testing` tem um executor com `[Fact]`, `[Theory]`, `[InlineData]` e `Assert`, com os mesmos nomes e ordem do xUnit. Cada projeto de testes é um programa que roda os próprios testes.

## Alternativas

- **xUnit ou MSTest**: completos e conhecidos, integrados aos editores e ao `dotnet test`. Seria um pacote só dos testes, mas ainda código dos outros rodando no PC de quem contribui.
- **Testes sem executor**: uma lista de conferências em um arquivo. Funcionou no começo, mas ninguém mais conseguia ler.

## Consequências

- Nada para baixar, e os testes começam rápido.
- O `dotnet test` e a janela de testes dos editores não os encontram. Use `tools/test.ps1`.
- Não há execução em paralelo nem cobertura.
- Se isso virar um limite, trocar pelo xUnit é incluir o pacote, mudar `<Using Include="AuraDock.Testing" />` para `Xunit` e remover o `Program.cs`.
