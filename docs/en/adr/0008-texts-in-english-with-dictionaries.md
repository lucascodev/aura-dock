# 0008. Texts in English in the code, with a dictionary for each language

Date: 2026-12-24. Status: accepted.

## Context

The interface was only in Brazilian Portuguese, with the texts written in the screens. People from other countries could read the code and the documents, but not use the app. There are more than 1,300 texts, in all four layers.

## Decision

1. The code has the text in English, inside `T("…")`. English is also what appears when Windows is in a language that we do not have.
2. Each other language is a JSON file, from the English to the translation. It goes inside the program.
3. The language is chosen once, before the first window. Changing it closes Aura Dock and opens it again.
4. The tests read the texts from the code, and fail when a translation is missing or left over.
5. Dates, hours and numbers keep following the region of Windows. Only the names of days and months, and the order of a date written in full, follow the language.
6. The log is always in English.

## Alternatives

- **`.resx` files of .NET**: each text needs an invented name, and the screen no longer shows what it says. The names of more than 1,300 texts would have to be kept.
- **A package for translations**: against [ADR 0001](0001-csharp-wpf-no-dependencies.md).
- **Changing the language without closing**: every text would have to be watched for changes. That is a lot of code for something done once.

## Consequences

- The screen is readable in the code, and the page of the project works the same way.
- Correcting an English text also means correcting the key in the dictionary. The tests say so.
- `Translator` is global, like the current culture of .NET. Tests that change it put it back.
- Files keep names that do not change with the language, such as the folder `Minhas imagens`.
- The texts that come from Windows, such as the names of its apps and some errors, stay in the language of Windows.
