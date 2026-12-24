# Versões

[English](../en/releasing.md)

## Número

[Versionamento Semântico](https://semver.org/lang/pt-BR/), em `Directory.Build.props`:

| Parte | Sobe quando |
|---|---|
| Maior | Configurações da versão anterior deixam de funcionar |
| Menor | Há algo novo |
| Correção | Há só correções |

Enquanto a maior for 0, uma versão menor pode mudar configurações.

## Publicar

1. Faça a lista de [Conferir olhando](testing.md#conferir-olhando).
2. Mude `<Version>` em `Directory.Build.props`.
3. Nas duas listas de mudanças, troque "Não lançado" pela versão e a data.
4. Abra um pull request para a `main`, espere o CI e faça o merge. A `main` não aceita envio direto.
5. Crie e envie a tag. Uma tag enviada não pode ser movida nem apagada:

   ```powershell
   git tag v0.1.0
   git push origin v0.1.0
   ```

6. O workflow `Release` testa, empacota e cria um **rascunho** no GitHub, com o zip e o SHA-256 dele.
7. Baixe o zip em outro PC, abra, e publique o rascunho.

## Assinatura

O programa ainda não é assinado, então o SmartScreen avisa quem baixa. Até lá, qualquer pessoa pode confirmar que um zip foi compilado a partir deste código pelo GitHub:

```powershell
gh attestation verify AuraDock-0.1.0-win-x64.zip --repo lucascodev/aura-dock
```

## Voltar atrás

Marque a versão como pré-lançamento, diga o motivo nas notas e publique uma correção com número novo. Nunca troque o arquivo de uma versão publicada.
