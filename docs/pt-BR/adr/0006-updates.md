# 0006. Atualização pelo GitHub, só quando pedida

Data: 2026-12-23. Situação: aceita.

## Contexto

Quem instala uma versão precisa saber das próximas, principalmente quando uma delas corrige um problema de segurança. O app prometia não usar a internet sozinho, e um atualizador baixa e executa um programa, que é o que um atacante gostaria de controlar.

## Decisão

1. A busca acontece quando a pessoa clica em **Procurar**, ou uma vez por dia se ela ligar o aviso, que vem desligado.
2. O app pergunta ao GitHub qual é a versão publicada mais nova. A consulta não leva dados da pessoa nem do computador.
3. Só é aceito um instalador das releases deste repositório, por HTTPS.
4. O arquivo precisa ter o tamanho e o SHA-256 que o GitHub informa. Ele fica aberto da conferência até o instalador começar, para não poder ser trocado.
5. Nada é instalado sem confirmação. O instalador fecha o dock e o abre de novo.
6. Uma cópia do zip só abre a página do download, porque não há instalação para substituir.

## Alternativas

- **Aviso ligado desde o início**: mais gente atualizaria, mas o app usaria a internet sem ninguém pedir.
- **Atualização silenciosa**: fecha o terminal e as janelas do app sem avisar.
- **Só o winget**: seguro e gratuito, mas a maioria das pessoas não conhece, e cada versão demora para ser aceita lá.
- **Uma biblioteca de atualização**: faz mais, mas seria o primeiro pacote de terceiros no app.

## Consequências

- Quem não liga o aviso precisa se lembrar de procurar.
- O hash prova que o arquivo chegou inteiro, não quem o fez. Quem controlasse a conta do GitHub poderia publicar uma versão falsa. A assinatura digital, ainda pendente, reduz isso.
- O nome do instalador e o `/REOPEN=1` passam a ser um contrato com as versões já instaladas. Mudá-los quebra a atualização de quem tem uma antiga.
