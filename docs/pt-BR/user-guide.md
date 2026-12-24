# Guia do usuário

[English](../en/user-guide.md)

## Instalar e remover

O instalador põe o Aura Dock em `%LOCALAPPDATA%\Programs\Aura Dock`, só para a sua conta e sem pedir administrador. Suas configurações são mantidas quando ele atualiza.

Para atualizar, abra **Configurações > Aura Dock** e escolha **Procurar**. Se houver versão nova, **Atualizar** baixa, fecha o dock, instala e abre de novo. Ligue **Avisar quando houver versão nova** para ser avisado uma vez por dia. Se você usa o zip, o botão abre a página do download. Rodar o instalador mais novo por conta própria também funciona.

Para remover, use **Configurações > Aplicativos > Aplicativos instalados** no Windows. Ele pergunta se você quer apagar também as configurações, e mantém se você disser que não. As imagens que você pôs em `wallpapers` ficam na pasta.

## Fechar

Botão direito no dock > **Fechar o dock**. A barra do Windows volta sozinha. Se não voltar, rode `Stop-Process -Name explorer -Force`.

## Idioma

O Aura Dock está em inglês e em português do Brasil. Ele abre no idioma do Windows, e em inglês quando não tem esse idioma. Para escolher outro, abra **Configurações** > **Aura Dock** > **Idioma (Language)**. Ele fecha e abre de novo, e o que estiver rodando no terminal dele termina.

Datas, horas e números seguem a região do Windows, que pode ser mudada em **Configurações** > **Data, hora e idioma**.

## Estilos

Em **Personalizar tema** > **Estilo do sistema**, ou no menu do dock, escolha entre **macOS** e **Linux (GNOME)**. A troca é na hora, e cada estilo guarda os próprios ajustes. Favoritos, apps escondidos, atalhos e área de trabalho valem para os dois.

O GNOME traz barra preta com relógio no centro, botões da janela à direita, dock sem ampliação com o botão Apps no fim, calendário ao lado das notificações e a tela **Atividades**, com todas as janelas abertas e a busca. Ela abre na tecla Windows, no canto superior esquerdo ou pela barra. No macOS, ligue em **Atalhos** > **O que a tecla Windows abre**.

## Atalhos

Enquanto o dock está aberto, estes atalhos abrem as janelas dele no lugar das do Windows. Cada um pode ser desligado em **Personalizar tema** > **Atalhos**.

| Atalho | Abre |
|---|---|
| Windows | Apps |
| Win+E | Arquivos |
| Win+I | Configurações |
| Win+A | Ajustes rápidos |
| Win+N | Calendário e notificações |
| Win+S | Busca |
| Ctrl+Shift+Esc | Gerenciador de Tarefas |

Com um programa aberto como administrador na frente, o Windows não deixa o dock ver as teclas e abre a versão dele.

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
| `dock.indicator` | `dot`, `line`, `none` |
| `appearance.iconStyle` | `vivid`, `original`, `singleColor`, `glass`, `gray` |
| `animation.launch` | `bounce`, `pulse`, `spin`, `none` |
| `animation.minimize` | `genie`, `scale`, `none` (usa a do Windows) |
| `topBar.background` | `transparent`, `glass`, `solid` |
| `topBar.textColor` | `auto` ou uma cor, como `#FFFFFF` |
| `topBar.clock` | `right`, `center` |
| `header.enabled` | `true`, `false` (deixa o header do Windows em todos os apps) |
| `header.replaceAppButtons` | `true`, `false` (mantém os botões originais nos apps com header próprio) |
| `header.excludedApps` | Processos que mantêm o header do Windows, como `["regedit"]` |
| `desktop.order` | `free`, `name`, `type`, `modified`, `size` |
| `desktop.side` | `right`, `left` |
| `menu.entrance` | `grow`, `slide`, `fade`, `none` |
| `launcher.layout` | `fullScreen`, `panel`, `list` |
| `panels.today` | `circle`, `square` |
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

| Atalho | Ação |
|---|---|
| `Espaço` | Visualização rápida |
| `Ctrl+L` | Digitar um caminho, como `\\servidor\pasta` |
| `Ctrl+K` | Conectar a servidor |
| `Ctrl+N` | Nova janela |
| `Ctrl+H` | Mostrar arquivos ocultos |
| `Enter` na busca | Buscar também nas subpastas |
| `Shift+Delete` | Excluir sem passar pela Lixeira |
| `F2` | Renomear o que está selecionado, um item ou vários |
| `Ctrl+Z` | Desfazer a última renomeação |

Para renomear vários itens, selecione todos e aperte `F2`. Há três jeitos: trocar um texto, adicionar um texto antes ou depois do nome, ou dar um nome só com um número, como `Viagem 01.jpg`. A janela mostra cada nome antes e depois, e nada muda até você confirmar. Os números seguem a ordem da tela, e a extensão dos arquivos é mantida.

Nenhum arquivo é substituído: com um nome repetido ou que já existe, o botão de confirmar fica desligado. Se um dos itens não puder ser renomeado, os outros voltam aos nomes de antes. `Ctrl+Z` desfaz até 20 renomeações, até o dock fechar.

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
- O desfoque do dock e dos menus usa o papel de parede, não as janelas atrás.
- As notificações dependem da permissão do Windows, em Privacidade e segurança. Os avisos que surgem na tela continuam sendo os do Windows.
- Instalar atualizações, senhas, PIN e criptografia continuam no Windows.
