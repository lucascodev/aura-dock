# Documentação técnica

[English](../en/README.md)

| Documento | O que responde |
|---|---|
| [Guia do usuário](user-guide.md) | Como usar e personalizar |
| [Requisitos](requirements.md) | O que ele precisa fazer, e com que qualidade |
| [Arquitetura](architecture.md) | Como o código é dividido e onde cada coisa fica |
| [Desenvolvimento](development.md) | Como preparar o PC, compilar, rodar e achar problemas |
| [Testes](testing.md) | O que é testado, como, e o que se confere olhando |
| [Versões](releasing.md) | Como uma versão é numerada, empacotada e publicada |
| [Política de assinatura de código](code-signing.md) | Quem aprova uma release e o que é assinado |
| [Marca](brand.md) | Como usar o símbolo, o nome, as cores e a voz |

## Decisões

Cada escolha importante tem um registro com o contexto, as alternativas e as consequências.

| Decisão | Resumo |
|---|---|
| [0001](adr/0001-csharp-wpf-no-dependencies.md) | C# e WPF, sem pacotes de terceiros |
| [0002](adr/0002-one-app-with-styles.md) | Um app com estilos, em vez de um app por sistema |
| [0003](adr/0003-organized-by-context.md) | Pastas por contexto dentro de cada camada |
| [0004](adr/0004-security-model.md) | Modelo de segurança |
| [0005](adr/0005-own-test-runner.md) | Um executor de testes pequeno e próprio |
| [0006](adr/0006-updates.md) | Atualização pelo GitHub, só quando pedida |

Para registrar outra, copie o [modelo](adr/template.md) com o próximo número.
