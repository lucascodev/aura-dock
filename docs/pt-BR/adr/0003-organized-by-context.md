# 0003. Organização por contexto

Data: 2026-12-23. Situação: aceita.

## Contexto

As quatro camadas estavam separadas, mas cada uma juntava arquivos de assuntos diferentes na mesma pasta: 97 em `UseCases/Abstractions`, 75 em `Infrastructure/Native`, 38 em `Domain/Theming`. Mexer em um assunto exigia procurar em várias listas longas. Trechos pequenos também se repetiam, como a leitura de JSON (11 vezes).

## Decisão

As camadas continuam. Dentro de cada uma, a pasta é o contexto, com o mesmo nome em todas. O mapa está em [Arquitetura](../architecture.md).

1. O namespace é o caminho da pasta.
2. Um tipo por arquivo.
3. A interface fica no contexto que a usa, em `UseCases`. Não existe pasta só de interfaces.
4. Código vai para `Common` quando dois contextos precisam dele, não antes.
5. A partir de uns 15 arquivos, a pasta é dividida por assunto. `Native/Libraries` é a exceção, com um arquivo por biblioteca.
6. `Domain` não referencia ninguém, e `UseCases` só referencia `Domain`.
7. Os objetos são criados em `Desktop/Composition`, a única pasta das telas que conhece `Infrastructure`.
8. O nome de uma pasta não repete tipo ou namespace do WPF.

## Alternativas

- **Um projeto por contexto**: o compilador garantiria a separação, mas seriam mais de 40 projetos e uma compilação mais lenta.
- **Pastas por tipo (`Interfaces`, `Services`, `Views`)**: é o que havia, e voltaria a crescer do mesmo jeito.

## Consequências

- Um assunto tem o mesmo nome em todas as camadas.
- Mover um arquivo exige mudar o namespace dele.
- A compilação falha se uma tela usar `Infrastructure` (`CheckLayers`, no projeto `Desktop`). A exceção é o `App.xaml.cs`, que inicia o app.
- As janelas pegam o que precisam do sistema em `WindowPlatform`, um acesso global definido uma vez pela composição.
