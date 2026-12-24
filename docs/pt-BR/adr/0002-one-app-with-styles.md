# 0002. Um app só, com estilos

Data: 2026-12-23. Situação: aceita.

## Contexto

O Aura Dock começou inspirado no macOS. A versão com visual do Linux podia ser outro app ou uma opção do mesmo.

## Decisão

Um app só. `ShellStyle` diz qual visual está em uso, e o resto são opções do tema (`BarMenu`, `WindowButtonStyle`, `PanelLayout`, `TileStyle`, `LauncherTarget`). Cada estilo é um conjunto pronto dessas opções, em `ThemePresets`.

`StyleSwitcher` guarda como cada estilo ficou em `style-*.json`, e mantém o que é da pessoa: favoritos, apps escondidos, os atalhos desligados e a área de trabalho.

## Alternativas

- **Um app por sistema**: cada um poderia ser mais simples, mas toda correção seria feita duas vezes.

## Consequências

- Uma correção vale para todos os estilos, e trocar não exige fechar o app.
- As telas perguntam pela opção, não pelo estilo. As exceções são os ícones Apps e Arquivos do dock e as opções deixadas no automático, como as teclas dos atalhos. Então dá para misturar, como os botões do GNOME no macOS.
- Um estilo novo é um conjunto novo de opções, e só precisa de código no que ainda não existe. O KDE precisou da barra junto com o dock, do menu com categorias e dos botões de janela com setas, que agora também servem aos outros.
