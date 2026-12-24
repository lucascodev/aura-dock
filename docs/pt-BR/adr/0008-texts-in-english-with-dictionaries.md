# 0008. Textos em inglês no código, com um dicionário para cada idioma

Data: 2026-12-24. Situação: aceita.

## Contexto

A interface estava só em português do Brasil, com os textos escritos nas telas. Pessoas de outros países conseguiam ler o código e os documentos, mas não usar o app. São mais de 1.300 textos, nas quatro camadas.

## Decisão

1. O código tem o texto em inglês, dentro de `T("…")`. O inglês também é o que aparece quando o Windows está em um idioma que não temos.
2. Cada outro idioma é um arquivo JSON, do inglês para a tradução. Ele vai dentro do programa.
3. O idioma é escolhido uma vez, antes da primeira janela. Trocar fecha o Aura Dock e abre de novo.
4. Os testes leem os textos do código, e falham quando falta ou sobra uma tradução.
5. Datas, horas e números continuam seguindo a região do Windows. Só os nomes de dias e meses, e a ordem de uma data por extenso, seguem o idioma.
6. O log é sempre em inglês.

## Alternativas

- **Arquivos `.resx` do .NET**: cada texto precisa de um nome inventado, e a tela deixa de mostrar o que diz. Seria preciso manter os nomes de mais de 1.300 textos.
- **Um pacote de tradução**: contra o [ADR 0001](0001-csharp-wpf-no-dependencies.md).
- **Trocar o idioma sem fechar**: todo texto teria que ser vigiado. É muito código para algo que se faz uma vez.

## Consequências

- A tela é legível no código, e a página do projeto funciona do mesmo jeito.
- Corrigir um texto em inglês também pede corrigir a chave no dicionário. Os testes avisam.
- O `Translator` é global, como a cultura atual do .NET. Os testes que mexem nele o devolvem como estava.
- Os arquivos guardam nomes que não mudam com o idioma, como a pasta `Minhas imagens`.
- Os textos que vêm do Windows, como os nomes dos apps dele e alguns erros, ficam no idioma do Windows.
