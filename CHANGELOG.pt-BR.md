# Mudanças

[English](CHANGELOG.md)

O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/), e as versões seguem o [Versionamento Semântico](https://semver.org/lang/pt-BR/).

## [0.8.1] - 2026-12-28

O Aura Dock acompanha a escala da tela enquanto está aberto, e as janelas minimizadas pousam no ícone delas.

### Alterado

- As janelas do Aura Dock têm animação ao voltar, como as dos apps.
- Minimizar e reabrir janelas usa cerca de 100 MB a menos de memória em uma tela de 1920 x 1200.

### Corrigido

- Quando a escala ou a resolução da tela muda com o Aura Dock aberto, a barra e o dock não cobrem mais as janelas. Tudo acompanha a nova escala e continua nítido, sem precisar abrir o app de novo.
- Com a escala acima de 100%, o menu da barra abria longe do ponteiro.
- Com a escala da tela acima de 100%, a animação de minimizar ficava maior que a janela e terminava ao lado do ícone.
- Com o ponteiro sobre o dock, a animação não acompanhava o ícone enquanto ele mudava de tamanho.
- Quando uma janela voltava, o fim da animação anterior aparecia por um instante antes da nova.

## [0.8.0] - 2026-12-28

O Arquivos renomeia, formata e ejeta uma unidade pelo próprio menu dela.

### Adicionado

- O menu de uma unidade em **Arquivos** tem **Renomear…** e **Formatar…**, na barra lateral e em **Este PC**. Formatar abre a janela do Windows, e a unidade do Windows nunca é oferecida.

### Corrigido

- **Ejetar** aparece no menu de uma unidade removível em **Este PC**, e não só na barra lateral.

## [0.7.0] - 2026-12-27

O Aura Dock recebe quem chega, conta o que cada versão trouxe e mostra as próprias janelas no dock.

### Adicionado

- Uma janela de boas-vindas abre depois de instalar e depois de cada atualização, com os primeiros passos, as opções que vêm desligadas e o que a versão trouxe. **Não mostrar de novo** faz ela parar, e ela continua em **Configurações** > **Aura Dock**.

### Alterado

- Com **Avisar quando houver versão nova** ligado, a página do Aura Dock nas configurações procura versão nova ao abrir, no máximo uma vez por hora, e mostra sem o **Procurar**. Clicar no aviso abre a página já com a versão nova.

### Corrigido

- As janelas do Aura Dock aparecem no dock enquanto estão abertas, cada uma com o próprio ícone e nome: o Gerenciador de Tarefas, Sobre este PC, os ajustes do Aura Dock e as boas-vindas. **Terminal**, **Configurações** e **Lixeira** também mostram quando estão abertos.
- **Arquivos** não aparece mais como aberto por causa de outra janela do Aura Dock.

## [0.6.1] - 2026-12-27

### Corrigido

- Sites instalados como apps pelo Chrome têm o próprio ícone no dock, com as janelas deles, em vez de abrir dentro do ícone do navegador. Remover um do dock não remove mais os outros.

## [0.6.0] - 2026-12-25

O gerenciador de arquivos reencontra o que acabou de ser usado e abre os arquivos compactados que as pessoas recebem. Tudo funciona nos três estilos.

### Adicionado

- **Recentes** na barra lateral do gerenciador de arquivos mostra os últimos arquivos usados, com o mais novo primeiro. Ele segue a configuração do Windows que desliga os arquivos recentes.
- O que é aberto no gerenciador de arquivos e na área de trabalho também entra nos arquivos recentes do Windows.
- **Extrair aqui** abre arquivos `.7z`, `.rar` e `.tar`, com o que o Windows 11 já tem. Um `.rar` dividido em partes é extraído inteiro.

### Corrigido

- Uma extração que falha não deixa uma pasta com só alguns dos arquivos.

## [0.5.0] - 2026-12-25

O gerenciador de arquivos mostra quanto cada coisa ocupa e poupa passos no que se faz todo dia. Tudo funciona nos três estilos.

### Adicionado

- **Informações** de vários itens de uma vez no menu dos arquivos e da área de trabalho, ou com `Alt+Enter`: o tamanho total, o que há dentro das pastas e quais itens ocupam mais.
- O rodapé do gerenciador de arquivos mostra quantos itens estão selecionados, e o tamanho quando são arquivos.
- Com várias pastas selecionadas, o painel de informações também calcula o tamanho delas.
- **Abrir** e `Enter` abrem tudo o que está selecionado. No gerenciador de arquivos, cada pasta abre em uma nova aba.
- **Nova pasta com a seleção…** (`Ctrl+Alt+N`) cria uma pasta e move os itens selecionados para ela. `Ctrl+Z` desfaz as duas coisas de uma vez.
- Dá para soltar arquivos nos locais da barra lateral: pastas, discos e favoritos.
- O rodapé do gerenciador de arquivos mostra o espaço livre do disco.
- **Calcular o tamanho das pastas**, no botão **Ordenar** ou no menu da pasta: cada pasta mostra quanto ocupa, da maior para a menor.
- `Ctrl+V` salva uma imagem copiada ou uma captura de tela como arquivo PNG, no gerenciador de arquivos e na área de trabalho.
- `Ctrl+Shift+T` abre de novo as abas que foram fechadas, no mesmo lugar e com as mesmas pastas.
- O gerenciador de arquivos lembra a ordenação escolhida.

### Corrigido

- No gerenciador de arquivos, arrastar um entre vários itens selecionados leva todos. Antes, os outros perdiam a seleção e ficavam para trás.

## [0.4.2] - 2026-12-25

### Corrigido

- Ao mudar o estilo ou as cores, as janelas do Aura Dock que estão abertas acompanham na hora: os arquivos, o terminal, as configurações, o Gerenciador de Tarefas e as outras. Antes, era preciso fechar e abrir de novo.

## [0.4.1] - 2026-12-25

### Corrigido

- No gerenciador de arquivos, os ícones voltam a aparecer lado a lado, em vez de um em cada linha no meio da janela.

## [0.4.0] - 2026-12-24

O gerenciador de arquivos ganha o que as pessoas conhecem dos do macOS, do GNOME e do KDE. Tudo funciona nos três estilos.

### Adicionado

- Duas pastas lado a lado no gerenciador de arquivos com `F3`, e `Shift+F5` e `Shift+F6` para copiar ou mover de uma para a outra.
- Painel de informações no gerenciador de arquivos com `F11`: prévia, tipo, tamanho e datas do que está selecionado.
- Terminal no gerenciador de arquivos com `F4`. O shell acompanha a pasta da tela, e a pasta acompanha o shell.
- Colunas e galeria no gerenciador de arquivos, além de ícones e lista, com `Ctrl+1` a `Ctrl+4`. Nas colunas, cada pasta abre ao lado da anterior. Na galeria, uma prévia grande fica acima dos outros arquivos.
- Grupos por tipo, data ou tamanho no gerenciador de arquivos. A visualização e os grupos ficam guardados para a próxima vez.
- Etiquetas coloridas para arquivos e pastas, com `Alt+1` a `Alt+7` ou pelo menu, e uma seção para elas na barra lateral.
- Seleção por padrão no gerenciador de arquivos com `Ctrl+S`, como `*.jpg`, e `Ctrl+Shift+I` para inverter a seleção.
- Novos documentos a partir dos arquivos da sua pasta de modelos, no gerenciador de arquivos e na área de trabalho.

### Corrigido

- No gerenciador de arquivos, o que está selecionado continua selecionado quando outra coisa muda na pasta.

## [0.3.0] - 2026-12-24

Chega o estilo KDE, e o gerenciador de arquivos ganha abas, desfazer e uma janela própria para as transferências.

### Adicionado

- Renomear vários arquivos de uma vez, no gerenciador de arquivos e na área de trabalho: trocar um texto, adicionar um texto ou dar um nome com número. A janela mostra os nomes antes e depois.
- Abas no gerenciador de arquivos, com `Ctrl+T`, `Ctrl+W` e `Ctrl+Tab`. O botão do meio abre uma pasta em uma aba, e dá para arrastar arquivos de uma aba para outra.
- `Ctrl+Z` desfaz as últimas mudanças nos arquivos: copiar, mover, renomear, criar, compactar, extrair e mover para a Lixeira.
- `Ctrl` com `+`, `-`, `0` ou a roda do mouse muda o tamanho dos ícones no gerenciador de arquivos.
- Copiar, mover e excluir arquivos, aqui ou no Explorador, mostram o progresso em uma janela com o visual do estilo, com pausar e cancelar. Dá para desligar em **Personalizar tema** > **Arquivos**.
- Estilo KDE, com um painel só embaixo, o menu com categorias, um botão que mostra a área de trabalho e versões clara, escura e encostada.
- Cada estilo tem os atalhos do sistema dele, como `Win+Espaço` para a busca no macOS, `Win+A` para os apps no GNOME e `Win+W` para as janelas abertas no KDE. Dá para usar as teclas de outro sistema sem mudar o visual, e as configurações listam as que estão em uso.
- `Win+1` a `Win+9` abrem os apps do dock.
- Opções do mouse: a rolagem e o botão do meio sobre os ícones do dock, minimizar ao clicar no ícone da janela em uso e mudar o volume rolando sobre o som.
- Opções novas no tema: lugar da barra, formato da data, cantos dos painéis e ajustes rápidos em peças soltas.

### Alterado

- Os estilos macOS e GNOME estão mais próximos das versões atuais desses sistemas. Para ver isso em um estilo que você já usa, escolha uma das variações dele em **Personalizar tema**.
- No macOS, os apps abrem em um painel no meio da tela, e `Win+Espaço`, `Win+M`, `Win+H` e `Win+Q` agora fazem o que a Command faz no Mac. No GNOME, `Win+A`, `Win+S` e `Win+H` também seguem o sistema. Para voltar atrás, escolha **Windows** em **Personalizar tema** > **Atalhos** > **Mesmas teclas do**.

### Corrigido

- Depois de trocar o estilo ou o tamanho do dock, as janelas maximizadas não ficam mais embaixo dele.
- Minimizar muitas janelas de uma vez não fecha mais o Aura Dock.
- O som do Windows não aparece mais na bandeja ao lado do som da barra.
- Os painéis e menus dos apps da bandeja, como o OneDrive, abrem junto do ícone na barra.
- No GNOME, os botões das janelas do Aura Dock seguem a ordem do sistema: minimizar, maximizar e fechar.

## [0.2.0] - 2026-12-24

A interface agora também está em inglês.

### Adicionado

- Interface em inglês. O Aura Dock abre no idioma do Windows, e as configurações têm uma opção para escolher outro.
- Quatro papéis de parede: Aura Day, Aura Night, D20 e Keyboard.

### Alterado

- Oito papéis de parede foram redesenhados: Circuit, Code Rain, Servers, Monitor, Breeze, Dunes, Jade e Silk.

### Corrigido

- Com o Windows em inglês, o menu de apps põe na categoria certa apps do Windows como o Bloco de Notas e o Painel de Controle.

## [0.1.0] - 2026-12-23

Primeira versão pública.

### Adicionado

- Dock, barra superior, menus dos apps, ajustes rápidos, calendário e notificações.
- Menu de apps, busca e os atalhos da tecla Windows.
- Estilos macOS e GNOME, com editor do tema e dos apps do dock.
- Header e botões do estilo escolhido nas janelas dos outros apps.
- Animação de minimizar, encaixe, ajuste de janelas vizinhas e a visão das janelas abertas.
- Área de trabalho com widgets, papéis de parede, gerenciador de arquivos, lixeira, terminal e gerenciador de tarefas.
- Configurações do computador, de tela e som a armazenamento e contas.
- Instalador para uma conta só, sem administrador, que fecha o dock antes de atualizar ou remover.
- Busca de versão nova nas configurações, com aviso diário opcional, e atualização em um clique.
- Página Sobre, com a versão e um botão que copia o que ajuda a relatar um problema.

### Segurança

- Primeira revisão de segurança. O que ela encontrou está no [ADR 0004](docs/pt-BR/adr/0004-security-model.md).
