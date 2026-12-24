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
4. Com tudo na `develop`, abra um pull request da `develop` para a `main`, espere o CI e faça o merge. Nenhuma das duas aceita envio direto.
5. Na `main` atualizada, crie e envie a tag. Uma tag enviada não pode ser movida nem apagada:

   ```powershell
   git tag v0.1.0
   git push origin v0.1.0
   ```

6. O workflow `Release` testa, empacota e cria um **rascunho** no GitHub, com o instalador, o zip e o SHA-256 de cada um.
7. Baixe o instalador em outro PC, instale, abra o dock e publique o rascunho. Depois disso, os arquivos não podem mudar.
8. Envie a versão nova para o [winget](#winget).

## winget

O Windows instala a partir do [microsoft/winget-pkgs](https://github.com/microsoft/winget-pkgs), e cada versão é um pull request lá. Com a versão publicada:

```powershell
winget install Microsoft.WingetCreate
wingetcreate new https://github.com/lucascodev/aura-dock/releases/download/v0.1.0/AuraDock-0.1.0-win-x64-setup.exe
```

Use `lucascodev.AuraDock` como identificador e aceite o envio no fim. Nas próximas versões:

```powershell
wingetcreate update lucascodev.AuraDock --version 0.2.0 --urls <endereço do instalador> --submit
```

Os arquivos passam por antivírus, e uma pessoa pode revisar. Nunca mude o `AppId` do `installer/AuraDock.iss`, porque é por ele que uma versão instalada é reconhecida.

## Assinatura

O programa ainda não é assinado, então o SmartScreen avisa quem baixa. Até lá, qualquer pessoa pode confirmar que um arquivo foi compilado a partir deste código pelo GitHub:

```powershell
gh attestation verify AuraDock-0.1.0-win-x64-setup.exe --repo lucascodev/aura-dock
```

A [SignPath Foundation](https://signpath.org) assina projetos de código aberto de graça, mas só os que já têm uma versão lançada. O pedido vem depois da primeira versão e precisa de uma página com a política de assinatura. O editor que o Windows mostra será a SignPath Foundation. O aviso do SmartScreen some conforme os arquivos assinados ganham reputação, não logo depois de assinar.

As regras estão na [Política de assinatura de código](code-signing.md). A SignPath pede um link para ela nas notas de cada release.

## Voltar atrás

Marque a versão como pré-lançamento, diga o motivo nas notas e publique uma correção com número novo. Nunca troque o arquivo de uma versão publicada.
