# 0004. Modelo de segurança

Data: 2026-12-23. Situação: aceita.

## Contexto

O Aura Dock vai ser aberto e instalado no PC de outras pessoas. Ele observa o teclado, lê a tela, abre programas e pede administrador, então um erro nele vale mais para quem ataca do que em um app comum.

## Decisão

Todo texto que vem de fora é tratado como suspeito: nome de arquivo e pasta, saída do terminal, configuração de repositório, conteúdo de zip, nome de rede, de impressora e de conta.

1. Programa do Windows é chamado pelo caminho completo, com `SystemProgram`. Só pelo nome, outro arquivo pode ser aberto no lugar.
2. Argumentos vão em `ArgumentList`. Quando isso não é possível, o valor é validado antes.
3. O que roda como administrador passa por `Elevation`, com valores fixos ou validados em `UseCases`. O PowerShell elevado só procura comandos na pasta do Windows.
4. O que roda sozinho, sem um clique, não executa nada escolhido por terceiros nem acessa a rede. O aviso diário de versão nova é a exceção, e vem desligado. Veja o [ADR 0006](0006-updates.md).
5. Só endereços `http` e `https` são abertos a partir de um texto (`WebAddress`).
6. Senhas ficam nas janelas do Windows. Quando passam pelo app, não são guardadas nem registradas.
7. Apagar arquivos exige confirmação, não segue atalhos de pasta e confere de novo antes de apagar.
8. DLLs são carregadas só da pasta do sistema (`AssemblyInfo.cs`).
9. Nenhum pacote de terceiros no app. O `nuget.config` aceita só a fonte oficial.
10. As actions do CI são fixadas por commit.

## O que a primeira revisão encontrou

| Problema | Como era explorado | Correção |
|---|---|---|
| `;` no nome de uma pasta | "Abrir no Terminal" do Windows executava o resto do nome como comando | Argumentos separados e `;` escapado |
| `git status` automático | Um repositório recebido em zip podia definir um programa, executado só de entrar na pasta | `fsmonitor` desligado. Com filtro próprio, só o nome do branch é lido |
| Pasta informada pelo terminal | Um servidor SSH podia apontar para `\\servidor`, e o Windows enviava o acesso da pessoa para lá | Pastas de rede vindas do texto são ignoradas |
| Zip baixado da internet | Os arquivos extraídos perdiam o aviso do Windows antes de executar | A marca de origem passa para cada arquivo |
| Teclas invisíveis ao colar | Um texto copiado podia encerrar a proteção e executar comandos | Todas são removidas |
| PowerShell elevado | Um módulo falso na pasta da pessoa podia rodar como administrador | Só os módulos do Windows |
| Programas chamados pelo nome | Um arquivo com o mesmo nome podia abrir no lugar | Caminho completo |
| App aberto como administrador | Tudo que ele abria também virava administrador | Ele avisa e fecha |
| Dados pessoais no repositório | O `.gitignore` deixava passar histórico, notas e configurações | A pasta `config` inteira é ignorada |

## Consequências

- Em uma pasta de rede, a barra do terminal continua mostrando a última pasta local.
- Repositórios com filtro definido neles mostram o branch, mas não a quantidade de mudanças.
- Pendente: assinatura digital do programa.
- Pendente: revisão por alguém de fora.
