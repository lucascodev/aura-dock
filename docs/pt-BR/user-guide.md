# Guia do usuário

[English](../en/user-guide.md)

## Instalar e remover

O instalador põe o Aura Dock em `%LOCALAPPDATA%\Programs\Aura Dock`, só para a sua conta e sem pedir administrador. Suas configurações são mantidas quando ele atualiza.

Para atualizar, abra **Configurações > Aura Dock** e escolha **Procurar**. Se houver versão nova, **Atualizar** baixa, fecha o dock, instala e abre de novo. Ligue **Avisar quando houver versão nova** para ser avisado uma vez por dia. Com ele ligado, esta página também procura ao abrir, no máximo uma vez por hora, e mostra a versão nova sem o **Procurar**. Se você usa o zip, o botão abre a página do download. Rodar o instalador mais novo por conta própria também funciona.

Para remover, use **Configurações > Aplicativos > Aplicativos instalados** no Windows. Ele pergunta se você quer apagar também as configurações, e mantém se você disser que não. As imagens que você pôs em `wallpapers` ficam na pasta.

## Boas-vindas

Depois de instalar, e depois de cada atualização, o Aura Dock abre uma janela com os primeiros passos, as opções que vêm desligadas e o que a versão trouxe. As novidades vêm de dentro do programa, sem usar a internet.

**Não mostrar de novo** faz a janela parar de abrir sozinha. Ela continua em **Configurações** > **Aura Dock** > **Boas-vindas e novidades**, e ali o mesmo botão faz ela voltar a abrir depois de cada atualização.

## Fechar

Botão direito no dock > **Fechar o dock**. A barra do Windows volta sozinha. Se não voltar, rode `Stop-Process -Name explorer -Force`.

## Idioma

O Aura Dock está em inglês e em português do Brasil. Ele abre no idioma do Windows, e em inglês quando não tem esse idioma. Para escolher outro, abra **Configurações** > **Aura Dock** > **Idioma (Language)**. Ele fecha e abre de novo, e o que estiver rodando no terminal dele termina.

Datas, horas e números seguem a região do Windows, que pode ser mudada em **Configurações** > **Data, hora e idioma**.

## Estilos

Em **Personalizar tema** > **Estilo do sistema**, ou no menu do dock, escolha entre **macOS**, **Linux (GNOME)** e **Linux (KDE)**. A troca é na hora, e cada estilo guarda os próprios ajustes. Favoritos, apps escondidos, os atalhos que você desligou e a área de trabalho valem para todos.

- O **macOS** traz barra transparente, botões coloridos à esquerda da janela, dock com ampliação, os apps em um painel no meio da tela e ajustes rápidos em peças de vidro soltas.
- O **GNOME** traz barra preta com relógio no centro, botões da janela à direita, dock sem ampliação com o botão Apps no fim e calendário ao lado das notificações.
- O **KDE** traz um painel só, embaixo, com o menu, os apps, a bandeja, o relógio e um botão que mostra a área de trabalho. Ele flutua, e encosta na borda da tela enquanto uma janela toca nele. O menu tem as categorias ao lado dos apps, e os botões da janela são setas.

GNOME e KDE também abrem a tela **Atividades**, com todas as janelas abertas e a busca, quando o mouse encosta no canto superior esquerdo. No macOS, ligue em **Personalizar tema** > **Barra superior**.

Cada estilo tem versões prontas em **Personalizar tema** > **Variações**. Uma atualização não muda o visual que você já usa. Para ter o visual novo de um estilo, escolha uma das variações dele.

## Atalhos

Enquanto o dock está aberto, ele responde aos atalhos do estilo escolhido. A tecla Windows faz o papel da Command no Mac e da Super ou Meta no Linux.

Em todos os estilos:

| Atalho | Ação |
|---|---|
| Windows | Apps, ou Atividades no GNOME |
| Win+E | Arquivos |
| Win+I | Configurações |
| Win+1 a Win+9 | App do dock naquela posição |
| Ctrl+Shift+Esc | Gerenciador de Tarefas |

Por estilo:

| Ação | macOS | GNOME | KDE |
|---|---|---|---|
| Busca | Win+Espaço, Win+S | Alt+F2 | Alt+Espaço, Alt+F2, Win+S |
| Apps | Windows | Win+A | Windows |
| Atividades | Win+Ctrl+↑ | Windows | Win+W |
| Ajustes rápidos | Win+A | Win+S | Win+A |
| Calendário e notificações | Win+N | Win+N, Win+M | Win+N |
| Terminal | | Ctrl+Alt+T | Ctrl+Alt+T |
| Minimizar a janela | Win+M | Win+H | Win+Page Down |
| Maximizar ou restaurar a janela | Win+Ctrl+F | | Win+Page Up |
| Ocultar o app | Win+H | | |
| Fechar as janelas do app | Win+Q | | |
| Esconder ou mostrar o dock | Win+Alt+D | | |
| Gerenciador de Tarefas | Win+Alt+Esc | | |
| Bloquear | Win+Ctrl+Q | | |
| Capturar a tela | Win+Shift+3, 4 ou 5 | | |

Em **Personalizar tema** > **Atalhos**, **Mesmas teclas do** usa as teclas de outro sistema, ou só as do Windows, sem mudar o visual. Cada grupo pode ser desligado, e as teclas dele voltam para o Windows. **Atalhos em uso** mostra o que está valendo agora.

Win+D, Win+L, Win+V e Win com as setas continuam com o Windows em todos os estilos.

Com um programa aberto como administrador na frente, o Windows não deixa o dock ver as teclas e abre a versão dele.

## Mouse

| Ação | macOS | GNOME | KDE |
|---|---|---|---|
| Botão do meio em um ícone do dock | Não faz nada | Janela nova | Janela nova |
| Clique no ícone da janela em uso | Não faz nada | Não faz nada | Minimiza |
| Rolar sobre o som da barra | Não faz nada | Volume | Volume |
| Botão do meio no som da barra | Não faz nada | Silencia | Silencia |

Tudo isso pode ser mudado em **Personalizar tema** > **Mouse**. Lá, rolar sobre um ícone do dock também pode trocar entre as janelas do app ou mudar o volume.

## App com várias janelas

Clicar no ícone de um app com duas ou mais janelas mostra todas, para escolher ou fechar. Em **Personalizar tema** > **Dock** > **Clique em app com várias janelas**, dá para passar para a próxima a cada clique.

## Personalizar

Botão direito no dock > **Personalizar tema** ou **Editar apps do dock**. As mudanças aparecem e são salvas na hora. **Desfazer** volta uma mudança por vez.

O mesmo pode ser feito nos arquivos. Eles ficam em `config\`, ou em `%APPDATA%\Aura Dock` quando essa pasta não existe ao lado do app, e valem assim que você salva.

| Arquivo | O que controla |
|---|---|
| `theme.json` | Cores, tamanhos, animações, barra, menus, painéis e menu de apps |
| `apps.json` | Apps do dock e a ordem deles |

Se um arquivo tiver erro, o último válido continua e o motivo vai para o `auradock.log`.

### Valores aceitos

| Campo | Opções |
|---|---|
| `dock.position` | `bottom`, `left`, `right` |
| `dock.iconShape` | `rounded`, `circle`, `none` |
| `dock.indicator` | `dot`, `line`, `highlight`, `none` |
| `appearance.iconStyle` | `vivid`, `original`, `singleColor`, `glass`, `gray` |
| `animation.launch` | `bounce`, `pulse`, `spin`, `none` |
| `animation.minimize` | `genie`, `scale`, `none` (usa a do Windows) |
| `topBar.placement` | `top`, `withDock` (um painel só, com o dock embaixo) |
| `topBar.background` | `transparent`, `glass`, `solid` |
| `topBar.textColor` | `auto` ou uma cor, como `#FFFFFF` |
| `topBar.clock` | `right`, `center` |
| `topBar.dateFormat` | `weekday`, `day`, `numbers` |
| `header.buttons` | `colors`, `symbols`, `arrows` |
| `header.enabled` | `true`, `false` (deixa o header do Windows em todos os apps) |
| `header.replaceAppButtons` | `true`, `false` (mantém os botões originais nos apps com header próprio) |
| `header.excludedApps` | Processos que mantêm o header do Windows, como `["regedit"]` |
| `desktop.order` | `free`, `name`, `type`, `modified`, `size` |
| `desktop.side` | `right`, `left` |
| `menu.entrance` | `grow`, `slide`, `fade`, `none` |
| `launcher.layout` | `fullScreen`, `panel`, `list`, `menu` |
| `panels.tiles` | `cards`, `pills`, `modules` |
| `panels.today` | `circle`, `square` |
| `shortcuts.keys` | `automatic` (as do estilo), `mac`, `gnome`, `kde`, `windows` |
| `mouse.dockWheel` | `none`, `switchWindows`, `volume` |
| `mouse.middleClick` | `none`, `newWindow`, `minimize`, `close` |
| `files.mode` | `dark`, `light` |
| `files.favorites` | Pastas da barra lateral, como `["D:\\Fotos"]` |

Para usar os originais do Windows, ponha `"enabled": false` em `launcher` (menu Iniciar) ou `panels` (calendário e ajustes rápidos).

### Adicionar um app

```json
{ "name": "Calculadora", "process": "CalculatorApp", "startApp": "Calculadora" }
{ "name": "Meu app", "process": "meuapp", "path": "C:\\Apps\\meuapp.exe" }
```

`startApp` é o nome no menu Iniciar. `process` é o nome do processo, usado para marcar o app como aberto. Com `"fullIcon": true`, o ícone aparece sem o bloco de fundo.

Os itens `{ "kind": "files" }`, `{ "kind": "settings" }` e `{ "kind": "terminal" }` abrem os do Aura Dock.

## Arquivos

Além das pastas e dos discos, a barra lateral mostra a rede, as unidades mapeadas e as distribuições do WSL. Botão direito em qualquer local abre as opções dele.

O menu de uma unidade, na barra lateral ou em **Este PC**, tem **Renomear…**, **Formatar…** e **Ejetar**, conforme o tipo dela. **Formatar…** abre a janela do Windows, onde você escolhe o sistema de arquivos e confirma, e apaga tudo o que está na unidade. Ele não aparece na unidade do Windows, nem com várias unidades selecionadas.

| Atalho | Ação |
|---|---|
| `Espaço` | Visualização rápida |
| `Ctrl+L` | Digitar um caminho, como `\\servidor\pasta` |
| `Ctrl+K` | Conectar a servidor |
| `Ctrl+N` | Nova janela |
| `Ctrl+T` | Nova aba |
| `Ctrl+W` | Fechar a aba, ou a janela quando for a última |
| `Ctrl+Shift+T` | Abrir de novo a última aba fechada |
| `Ctrl+Shift+W` | Fechar a janela com todas as abas |
| `Ctrl+Tab`, `Ctrl+Shift+Tab` | Próxima aba e aba anterior |
| Botão do meio em uma pasta | Abrir a pasta em uma nova aba |
| `F3` | Mostrar duas pastas lado a lado, ou fechar o lado em uso |
| `Ctrl+F3` | Ir para o outro lado |
| `Shift+F5`, `Shift+F6` | Copiar ou mover o que está selecionado para o outro lado |
| `F11` | Mostrar ou ocultar as informações |
| `Enter` | Abrir o que está selecionado, com cada pasta em uma nova aba quando são vários itens |
| `Ctrl+Alt+N` | Criar uma pasta e mover para ela o que está selecionado |
| `Alt+Enter` | Informações do que está selecionado, com o tamanho das pastas |
| `F4` | Mostrar ou ocultar o terminal |
| `Ctrl+1` a `Ctrl+4` | Ícones, lista, colunas ou galeria |
| `Alt+1` a `Alt+7` | Colocar uma etiqueta colorida no que está selecionado, ou tirar |
| `Ctrl` com `+`, `-` ou a roda do mouse | Ícones maiores ou menores |
| `Ctrl+0` | Tamanho normal dos ícones |
| `Ctrl+H` | Mostrar arquivos ocultos |
| `Ctrl+S` | Selecionar por padrão, como `*.jpg` |
| `Ctrl+Shift+I` | Inverter a seleção |
| `Enter` na busca | Buscar também nas subpastas |
| `Shift+Delete` | Excluir sem passar pela Lixeira |
| `F2` | Renomear o que está selecionado, um item ou vários |
| `Ctrl+V` | Colar o que foi copiado. Uma imagem que não está em um arquivo vira um arquivo PNG |
| `Ctrl+Z` | Desfazer a última mudança nos arquivos |

Para mover arquivos para a pasta de outra aba, arraste-os até a aba. Segure um instante sobre ela para abrir a aba e escolher uma pasta lá dentro.

Também dá para soltar arquivos nos locais da barra lateral. No mesmo disco eles são movidos, e para outro disco são copiados. Segure `Ctrl` para copiar sempre.

Para renomear vários itens, selecione todos e aperte `F2`. Há três jeitos: trocar um texto, adicionar um texto antes ou depois do nome, ou dar um nome só com um número, como `Viagem 01.jpg`. A janela mostra cada nome antes e depois, e nada muda até você confirmar. Os números seguem a ordem da tela, e a extensão dos arquivos é mantida.

Nenhum arquivo é substituído: com um nome repetido ou que já existe, o botão de confirmar fica desligado. Se um dos itens não puder ser renomeado, os outros voltam aos nomes de antes.

### Visualizações e grupos

O botão **Escolher a visualização** muda como os itens aparecem, e o botão **Ordenar** também separa os itens em grupos por tipo, data ou tamanho. Essas escolhas, e a ordenação, ficam guardadas para a próxima vez.

- **Ícones** e **Lista.**
- **Colunas.** Cada pasta abre ao lado da pasta em que ela está, e um arquivo mostra a prévia dele. `→` entra na pasta, e `←` volta para a coluna anterior. Um clique no espaço vazio de uma coluna vai para a pasta dela. O resultado de uma busca aparece como lista.
- **Galeria.** Uma prévia grande, com os outros arquivos em uma linha embaixo. Aqui os grupos só mudam a ordem, sem títulos. Arquivos que estão só na nuvem ficam sem prévia, para não serem baixados.

### Tamanho das pastas

No botão **Ordenar**, ou no menu do espaço vazio, escolha **Calcular o tamanho das pastas**. Os tamanhos aparecem conforme ficam prontos e, no fim, as pastas ficam da maior para a menor.

Pastas grandes demoram um pouco, porque tudo dentro delas é lido. Por isso o cálculo só acontece quando você pede. O mesmo menu interrompe o cálculo, e ir para outra pasta também. Quando algo muda dentro de uma pasta, o tamanho dela pode sumir ou ficar desatualizado: calcule de novo, ou aperte `F5` para limpar os tamanhos.

### Arquivos recentes

**Recentes**, no alto da barra lateral, mostra os últimos arquivos usados, no Aura Dock ou em outros programas, com o mais novo primeiro. Para ver onde um deles está, clique com o botão direito e escolha **Ir para a pasta do item**. No botão **Ordenar**, outra ordem vale só para esta lista, enquanto a aba estiver aberta.

São os próprios arquivos: o que for excluído ali vai para a lixeira. Pastas, arquivos que não existem mais e arquivos do WSL não aparecem.

A lista é do Windows, a mesma do Explorador. Para desligar, vá em **Configurações > Personalização > Iniciar** no Windows, ou nas opções do Explorador, em **Privacidade**. **Recentes** então sai da barra lateral, e o que você abre no Aura Dock deixa de entrar na lista.

### Etiquetas coloridas

Clique com o botão direito em um ou mais itens e escolha as cores. Um item pode ter várias. As etiquetas em uso aparecem na barra lateral, e um clique em uma delas mostra tudo que a tem, esteja onde estiver.

As etiquetas ficam em uma lista do Aura Dock, e os arquivos não são alterados. Elas acompanham o que é copiado, movido, renomeado, excluído ou desfeito no Aura Dock. Um item movido ou renomeado no Explorador perde as etiquetas.

### Selecionar por padrão

`Ctrl+S` seleciona os itens com nomes que seguem um padrão. A janela mostra quantos são enquanto você digita.

- `*` vale por qualquer texto, e `?` por uma letra só: `*.jpg` encontra as imagens JPG, e `viagem?.png` encontra `viagem1.png`.
- Use `;` entre vários padrões, como `*.jpg; *.png`.
- Sem `*` nem `?`, basta um pedaço do nome. Maiúsculas e acentos não fazem diferença.

### Documentos a partir de modelos

Clique com o botão direito no espaço vazio de uma pasta, ou na área de trabalho, e escolha **Novo a partir de um modelo…**. A lista mostra os arquivos da pasta de modelos do Windows, e o escolhido é copiado para a pasta com o nome dele e a data de hoje.

Para adicionar modelos, escolha **Adicionar modelos…**, ou **Abrir a pasta de modelos** quando já houver algum, e coloque ali os arquivos que você usa como ponto de partida: uma carta, uma planilha, uma página.

### Arquivos compactados

Clique com o botão direito em um arquivo compactado e escolha **Extrair aqui**. Os arquivos vão para uma pasta nova com o nome dele, e `Ctrl+Z` desfaz.

- Abre `.zip`, `.7z`, `.rar` e `.tar`, e também `.tar.gz`, `.tgz`, `.tar.bz2`, `.tar.xz` e `.tar.zst`. Todos menos o `.zip` precisam de um Windows 11 atualizado depois do fim de 2023. Sem isso, a opção não aparece para eles.
- Em um `.rar` dividido em partes, como `viagem.part1.rar`, coloque todas as partes na mesma pasta e extraia qualquer uma delas.
- Arquivos `.7z` e `.rar` com senha não são extraídos.
- Quando algo falha, nada fica para trás. Atalhos (links) dentro de arquivos `.7z`, `.rar` e `.tar` ficam de fora.

Para compactar, **Compactar em ZIP** cria um `.zip`.

### Duas pastas e painéis

Essas opções também estão no botão **Mais ferramentas**. Dá para arrastar as linhas entre as pastas e os painéis para mudar o tamanho.

- **Duas pastas.** A barra de ferramentas, a barra lateral e os atalhos agem no lado com o nome em destaque.
- **Informações.** Mostra uma prévia, o tipo, o tamanho e as datas do que está selecionado, ou da pasta quando nada está. O tamanho de uma pasta só é calculado quando você pede. Arquivos que estão só na nuvem, como os do OneDrive, ficam sem prévia, para não serem baixados.
- **Terminal.** Abre o shell das configurações do terminal na pasta da tela. Quando você muda de pasta, o shell vai junto, e um `cd` no shell muda a pasta. Enquanto um comando roda, ou com algo digitado, o shell espera. Com o foco no terminal, só o `F4` é do gerenciador de arquivos. O Prompt de Comando não acompanha até pastas de rede nem nomes com `%`.

### Desfazer

`Ctrl+Z` desfaz copiar, mover, renomear, criar, reunir itens em uma nova pasta, compactar, extrair e mover para a Lixeira. O menu da pasta mostra o que será desfeito. Dá para voltar até 20 mudanças, até o dock fechar.

- O que foi copiado ou criado vai para a Lixeira, e não é apagado.
- Nenhum arquivo é substituído quando um item volta para o lugar.
- O que foi excluído sem passar pela Lixeira, ou substituído por outro arquivo, não volta.

### Transferências de arquivos

Quando copiar, mover ou excluir demora mais que um instante, o progresso aparece em uma janela do Aura Dock, junto da barra, com os botões de pausar e cancelar. Vale também para o que é copiado no Explorador. Fechar a janela não para as transferências.

Quem faz o trabalho continua sendo o Windows, na mesma velocidade. Quando ele precisa perguntar algo, como substituir um arquivo, aparece a janela dele. Para usar sempre a janela do Windows, desligue **Personalizar tema** > **Arquivos** > **Mostrar as transferências de arquivos no Aura Dock**.

## Área de trabalho

O Aura Dock mostra os arquivos da sua pasta Área de Trabalho em uma janela própria, atrás dos apps. Os arquivos não mudam de lugar. Os ícones do Windows só ficam escondidos, e voltam ao fechar o dock ou com `"enabled": false` em `desktop`.

Os widgets (calendário, uso do PC, música e notas) são incluídos pelo botão direito no fundo. Para reorganizar tudo do zero, feche o dock e apague o `desktop.json` da pasta `state`.

## Configurações

Botões com **Windows ↗** abrem a página original, porque a Microsoft não permite que outros programas mudem aquilo.

- **Administrador**: renomear o PC ou uma conta, usuários, área de trabalho remota, ponto de restauração, DNS, IP fixo e pausa das atualizações mostram o pedido do Windows.
- **Filtro de cor e luz noturna**: são do Aura Dock e terminam quando ele fecha. Se a tela ficar ilegível, feche-o.
- **Cor do ponteiro**: antes de remover o Aura Dock, volte para **Branco**, porque os ponteiros ficam na pasta dele.
- **Limpeza**: só mexe em pastas de cache conhecidas, nunca segue atalhos para fora delas e sempre pergunta antes. Pastas de projeto, como `node_modules`, só aparecem quando o arquivo que as recria está ao lado, e são apagadas de vez. Arquivos grandes e repetidos vão para a Lixeira.
- **Partes não documentadas**: a escolha do dispositivo de som, o modo de energia, a escala da tela e a cor de destaque usam partes do Windows que a Microsoft não documenta. Podem parar em uma versão futura.

## Sobre e ajuda

**Configurações** > **Aura Dock** mostra a versão. **Copiar informações** copia as versões do Aura Dock e do Windows, a tela, o processador e a placa de vídeo, sem nada que identifique você, para colar ao contar um problema. **Pasta de configurações** abre a pasta com os ajustes e o `auradock.log`.

## Limites conhecidos

- Só o monitor principal tem o dock e a barra.
- O header inteiro só é trocado nos apps com a barra de título padrão. Nos que desenham o próprio, como navegadores e VS Code, só os botões mudam. Apps abertos como administrador ficam como estão.
- A animação de minimizar vale no monitor principal. Quando a janela volta por Alt+Tab, aparece direto.
- A janela minimizada vai para a própria miniatura no dock. Com **Mostrar janelas minimizadas** desligado em **Personalizar tema**, ela vai para o ícone do app.
- O desfoque do dock e dos menus usa o papel de parede, não as janelas atrás.
- As notificações dependem da permissão do Windows, em Privacidade e segurança. Os avisos que surgem na tela continuam sendo os do Windows.
- Instalar atualizações, senhas, PIN e criptografia continuam no Windows.
