# Segurança

[English](SECURITY.md)

## Avisar sobre uma falha

Não abra uma issue pública. Use **Security > Report a vulnerability** no GitHub e conte como repetir o problema, a versão do Windows e o que alguém conseguiria fazer com ele.

A correção sai na versão mais recente. Versões antigas não recebem correção.

## O que o Aura Dock acessa

O Aura Dock roda com as permissões da sua conta e se recusa a abrir como administrador, porque os apps abertos por ele herdariam esse acesso.

| O que faz | Por quê | O que fica guardado |
|---|---|---|
| Observa o teclado | Abrir as janelas dele em atalhos como Win+E | Nada. Só a tecla do atalho em andamento fica na memória |
| Lê a imagem da tela | Animar o minimizar e copiar a cor do header | Nada em disco. As imagens das janelas ficam na memória |
| Lê as notificações | Mostrar no painel | O número e a hora das que você limpou, sem o texto |
| Lê os arquivos recentes do Windows e acrescenta o que você abre nele | Mostrar em **Recentes** | Nada próprio. A lista é a do Windows |
| Lista os acessos salvos no Windows | Mostrar e remover em Contas | Nada. A senha não é lida |
| Guarda comandos do terminal | Sugerir e buscar | Os comandos e as pastas, em `terminal-history.json` |
| Pede administrador | Nomes, contas, rede, atualizações e opções do sistema | Nada. O Windows confirma cada pedido |

Ele não tem telemetria. A internet só é usada para procurar versão nova no GitHub, quando você pede ou liga o aviso diário em **Configurações > Aura Dock**. A consulta não leva nada sobre você ou o seu computador, mas o GitHub vê o seu endereço IP, como qualquer site. Nada é instalado sem você confirmar, como explica o [ADR 0006](docs/pt-BR/adr/0006-updates.md). A senha do Wi-Fi vai direto para o Windows. As de VPN e de servidores são digitadas em janelas do próprio Windows.

## Seus dados

Tudo fica na pasta `config`, ou em `%APPDATA%\Aura Dock` quando não existe uma pasta `config` ao lado do app. Os arquivos não são criptografados.

**Histórico do terminal.** Na primeira vez, ele copia o histórico do PowerShell e do Git Bash. Comandos que parecem ter senha, token ou chave são deixados de fora, mas esse filtro não reconhece todos os casos. Para apagar, use **Configurações > Terminal**.

**Registro de erros.** O `auradock.log` guarda nomes de apps e pode citar caminhos de pastas. Leia antes de anexar a uma issue.

## Onde instalar

Use uma pasta que só a sua conta altera, como `%LOCALAPPDATA%\Programs`. Pastas criadas direto em `C:\` costumam aceitar mudanças de qualquer conta do PC, que poderia trocar o programa.

## Fora do alcance

- Um programa que já roda na sua conta pode mudar os arquivos do Aura Dock, como pode com qualquer app instalado nela.
- O header e os botões são desenhados por cima dos outros apps. Isso não muda os programas, mas um antivírus pode estranhar, assim como a observação do teclado.
- Imagens, miniaturas e arquivos compactados como `.7z` e `.rar` são abertos pelos componentes do Windows. Mantenha o sistema atualizado.
