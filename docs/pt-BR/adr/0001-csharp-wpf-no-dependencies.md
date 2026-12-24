# 0001. C# e WPF, sem pacotes de terceiros

Data: 2026-12-23. Situação: aceita.

## Contexto

Um protótipo em PowerShell validou o visual, mas chegou ao limite com menus, painéis e menu de apps.

## Decisão

Usar C# com WPF e .NET 10, em quatro projetos separados por camada, sem pacotes de terceiros. Os objetos são criados à mão, em `Desktop/Composition`.

## Alternativas

- **Tauri e React**: mais fácil de estilizar, mas o acesso ao Windows exigiria Rust e gastaria mais memória.
- **Injetar código no Explorer**: mudaria a barra original, mas quebra em atualizações do Windows.

## Consequências

- Acesso direto ao Windows e instalação simples.
- Menos risco com código dos outros, e mais código próprio para manter.
- Menus, painéis e menu de apps são janelas próprias, porque os originais não aceitam outro visual.
- Notificações, rádios e mídia usam a parte WinRT do Windows. Por isso o alvo é `net10.0-windows10.0.19041.0`, e o NuGet baixa a referência do Windows SDK, que é da Microsoft.
