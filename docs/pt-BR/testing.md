# Testes

[English](../en/testing.md)

```powershell
.\tools\test.ps1
```

| Projeto | O que testa | Onde roda |
|---|---|---|
| `AuraDock.Tests` | Regras de `Domain` e `UseCases` | Qualquer sistema |
| `AuraDock.Infrastructure.Tests` | Arquivos, JSON, limpeza e estruturas do Windows | Windows |
| `AuraDock.Testing` | O executor. Veja o [ADR 0005](adr/0005-own-test-runner.md) | |
| `site/tests` | A página do projeto. Roda com `npm test`, veja [Desenvolvimento](development.md#página-do-projeto) | Qualquer sistema com Node |

Eles rodam em todo pull request.

## O que precisa de teste

1. **O que apaga arquivos.** Precisa provar o que é apagado e o que fica.
2. **O que confere texto de fora**, como nomes que vão para um comando.
3. **Regras e cálculos**, como encaixe, busca e horários.
4. **Um problema corrigido**, com um teste que falha sem a correção.

As telas não têm testes automáticos. Por isso as regras ficam fora delas.

## Como escrever

- Uma classe por tipo, com `Tests` no fim, na pasta do contexto.
- O nome diz o que deve acontecer: `KeepsWhatIsRecent`.
- O tempo vem do `ManualClock`, nunca do relógio de verdade.
- Os arquivos ficam no `TemporaryFolder`, que é apagado no fim.
- `[Fact]` para um caso, e `[Theory]` com `[InlineData]` para vários.

```csharp
[Theory]
[InlineData("node_modules", "readme.md")]
public void WithoutTheFileThatMakesItAgainItIsKept(string folder, string neighbor) =>
    Assert.False(LeftoverRules.IsLeftover(folder, [neighbor]));
```

## Conferir olhando

Antes de uma versão, ou depois de mexer em um destes:

- [ ] Fechar e ver a barra, os ícones e os headers voltarem
- [ ] Encerrar o processo à força, abrir e fechar de novo, e ver o mesmo
- [ ] Minimizar, restaurar, maximizar e encaixar janelas
- [ ] Dois monitores, e uma escala diferente de 100%
- [ ] Mude a escala da tela com o Aura Dock e uma janela maximizada abertos: a barra, o dock e as letras continuam nítidos, e nenhum dos dois cobre a janela
- [ ] Um jogo ou vídeo em tela cheia esconde o dock
- [ ] Trocar para cada estilo (macOS, GNOME e KDE) e voltar
- [ ] No KDE, a barra fica sobre o painel, e os dois somem e voltam juntos com **Esconder automaticamente**
- [ ] No KDE, o painel encosta na borda ao maximizar uma janela, e volta a flutuar ao restaurar ou minimizar
- [ ] Com uma janela maximizada, trocar o estilo e o tamanho dos ícones: a janela nunca fica embaixo do dock
- [ ] No KDE, a bandeja, o som e o relógio continuam visíveis depois de abrir o app, o menu de apps e as Atividades
- [ ] No KDE, o clique esquerdo e o direito em um app da bandeja, como o OneDrive, abrem o painel e o menu dele junto da barra
- [ ] No KDE, encostar no canto superior esquerdo da tela, e usar várias vezes o botão que mostra a área de trabalho com muitas janelas abertas
- [ ] Em cada estilo, testar a lista em **Personalizar tema** > **Atalhos** > **Atalhos em uso**
- [ ] Abrir o Gerenciador de Tarefas, Sobre este PC e os ajustes do Aura Dock: cada um aparece no dock com o ícone dele, um clique traz para a frente, e ele sai do dock ao fechar
- [ ] Rolar e apertar o botão do meio sobre o som da barra e sobre um ícone do dock
- [ ] Abrir todas as páginas das configurações, nos dois idiomas
- [ ] Trocar o idioma e ver o Aura Dock fechar e abrir de novo
- [ ] Apagar `state\welcome.json` da pasta de configurações e abrir o Aura Dock: as boas-vindas abrem uma vez, nos dois idiomas, e **Não mostrar de novo** faz parar
- [ ] Copiar uma pasta grande no Explorador e outra no Aura Dock: o progresso aparece no Aura Dock, e pausar, continuar e cancelar funcionam
- [ ] Copiar um arquivo sobre outro com o mesmo nome: a pergunta do Windows aparece
- [ ] Fechar o Aura Dock no meio de uma cópia: a janela do Windows volta e a cópia termina
- [ ] Extrair um zip, excluir e restaurar da Lixeira
- [ ] Extrair um `.7z`, um `.rar` e um `.rar` dividido em partes, depois tentar um com senha e um com uma parte faltando: aparece uma mensagem e nenhuma pasta sobra
- [ ] Nos arquivos, copiar, mover, criar uma pasta e excluir, e desfazer cada um com `Ctrl+Z`
- [ ] Abrir pastas em abas com `Ctrl+T` e o botão do meio, e arrastar um arquivo para outra aba
- [ ] Com os arquivos, o terminal e as configurações abertos, trocar entre os três estilos: as cores e o lado dos botões acompanham em cada janela, e o que está selecionado continua
- [ ] Abrir os arquivos em ícones, sem grupos, depois agrupar e tirar os grupos: os itens preenchem cada linha a partir da esquerda
- [ ] Mudar a visualização com `Ctrl+1` a `Ctrl+4`, fechar a janela e abrir de novo: a visualização e os grupos são os mesmos
- [ ] Nas colunas, andar pelas pastas com o mouse e com as setas, arrastar um arquivo de uma coluna para outra, e excluir a pasta que está aberta
- [ ] Na galeria, rolar com a roda e selecionar uma imagem, um texto e um arquivo que está só no OneDrive
- [ ] Abrir um arquivo, ver que ele aparece no alto de **Recentes**, ir para a pasta dele por ali, e desligar os arquivos recentes no Windows: o local sai da barra lateral
- [ ] Colocar etiquetas em arquivos e pastas, aqui e na área de trabalho, abrir uma etiqueta na barra lateral, e mover, renomear, excluir e desfazer o que tem etiqueta
- [ ] Selecionar com `Ctrl+S` e um padrão como `*.jpg; *.png`, em ícones e em colunas, e inverter com `Ctrl+Shift+I`
- [ ] Adicionar um modelo pelo menu de uma pasta, criar um documento com ele ali e na área de trabalho, e desfazer
- [ ] Mostrar duas pastas com `F3`, arrastar um arquivo de uma para a outra, e copiar e mover com `Shift+F5` e `Shift+F6`
- [ ] Selecionar várias pastas e arquivos, aqui e na área de trabalho, e ver o tamanho com `Alt+Enter`
- [ ] Abrir vários itens com `Enter`, e colocá-los em uma nova pasta com `Ctrl+Alt+N`, aqui e na área de trabalho, e desfazer
- [ ] Arrastar vários arquivos para uma pasta da barra lateral e para outro disco, e ver o espaço livre mudar
- [ ] Com um pendrive que possa ser apagado, renomear, formatar e ejetar pelo menu, na barra lateral e em **Este PC**
- [ ] Calcular o tamanho das pastas em uma pasta grande, interromper no meio, e entrar e sair de uma pasta
- [ ] Fazer uma captura de tela e colar em uma pasta e na área de trabalho, e desfazer
- [ ] Fechar duas abas, uma delas com duas pastas, e abrir de novo com `Ctrl+Shift+T`
- [ ] Ordenar por data, fechar a janela, e ver a mesma ordem em uma nova
- [ ] Mostrar as informações com `F11` e selecionar uma imagem, um texto, uma pasta e um arquivo que está só no OneDrive
- [ ] Mostrar o terminal com `F4`, mudar a pasta na tela e com `cd`, e fechar a janela com um comando rodando
- [ ] Mudar o tamanho dos ícones com `Ctrl` e a roda, fechar a janela e abrir de novo: o tamanho é o mesmo
- [ ] Abrir PowerShell e WSL no terminal
