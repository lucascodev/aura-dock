# 0009. Extrair .7z, .rar e .tar com a biblioteca do Windows

Data: 2026-12-25. Situação: aceita.

## Contexto

O .NET só abre `.zip`. As pessoas também recebem arquivos `.7z` e `.rar`, e o projeto não usa pacotes de terceiros. O Windows 11 abre esses formatos no Explorador desde uma atualização do fim de 2023, então o que faz isso já está no computador.

## Decisão

1. O `ArchiveReader` usa a `archiveint.dll`, o libarchive que vem com o Windows, carregada só da pasta do sistema.
2. Antes de oferecer **Extrair aqui**, o `ArchiveSupport` confere se a biblioteca existe e conhece os formatos. Sem ela, só o `.zip` é oferecido.
3. Só os formatos do menu são ligados: `.7z`, `.rar` e `.tar`, sozinho ou com gzip, bzip2, xz ou zstd.
4. Quem grava os arquivos é o Aura Dock, não a biblioteca. Cada nome passa pelo `ArchivedPath`, então nada sai da pasta nova. Atalhos (links) ficam de fora.
5. Extrai tudo, ou nada. O tamanho de cada arquivo é conferido, porque a biblioteca não reclama de uma parte que falta.
6. O `.zip` continua com o .NET.

## Alternativas

- **`tar.exe`**: vem com o Windows e é documentado, mas pula arquivos com letras fora do idioma do computador no nome, como japonês ou emoji.
- **As pastas do Explorador**: dependem de nenhum outro programa ter assumido o formato, e abrem janelas próprias.
- **Um pacote como o SharpCompress**: seria o primeiro de terceiros no app.

## Consequências

- Arquivos com senha não são extraídos, porque a biblioteca não os abre.
- A biblioteca é do Windows e não é documentada para outros programas. Se ela mudar, a opção some em vez de falhar.
- As correções de segurança dela chegam pelo Windows Update. Ela roda dentro do Aura Dock, então um erro grave nela fecharia o dock.
