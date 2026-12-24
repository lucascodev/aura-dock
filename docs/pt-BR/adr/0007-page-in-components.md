# 0007. Página do projeto em componentes, montada sem pacotes

Data: 2026-12-24. Situação: aceita.

## Contexto

A página funciona como o app: tem janelas, dock, configurações e terminal, em inglês e em português. Ela era dois arquivos HTML de 135 KB com a mesma estrutura, um script e um estilo. Cada mudança precisava ser feita duas vezes, e os dois idiomas já estavam diferentes em alguns pontos.

## Decisão

1. O que é publicado continua sendo HTML, CSS e JavaScript puros, sem nada para carregar de outros sites.
2. Cada parte da página é uma pasta, com o HTML, o estilo, os textos e o comportamento dela.
3. Um montador pequeno em Node escreve uma página para cada idioma a partir da mesma fonte. O inglês fica nos componentes, e o português em um dicionário.
4. A montagem falha quando falta ou sobra uma tradução.
5. O montador e os testes dele usam só o que vem com o Node.
6. Uma política de conteúdo na página aceita arquivos só do próprio site e não deixa enviar nada. Não há cookies, contador de visitas nem nada de outras empresas.

## Alternativas

- **HTML à mão**: não precisa de montagem, mas mantém a repetição e os erros que vêm com ela.
- **Web components no navegador**: separam as partes, mas o conteúdo só aparece depois que o script roda, o que é pior para buscadores e conexões lentas.
- **Astro ou Eleventy**: fazem isso e mais, mas trazem centenas de pacotes para atualizar por causa de uma página.
- **React ou Vue**: feitos para apps. A página carregaria mais código do que tem hoje.

## Consequências

- Quem muda a página precisa do Node e roda um comando para ver o resultado.
- O montador é nosso para manter. Se a página virar um site com muitas páginas, vale olhar o Astro de novo.
- Algo de outro site, como um vídeo ou um contador, não funciona enquanto a política em `head/content-policy.js` não mudar. É de propósito.
- O GitHub Pages não deixa enviar cabeçalhos. Por isso a página não consegue se recusar a aparecer dentro de outro site. O risco é pequeno, porque ela não tem login nem formulário.
- Uma tradução errada ou esquecida para o pull request, não o visitante.
