import portuguese from './pt-BR.json' with { type: 'json' };

// The first one is written in the components, so it has no dictionary.
export const languages = [
  { code: 'en', locale: 'en_US', name: 'English', folder: '', documents: 'docs/en', suffix: '', dictionary: null },
  { code: 'pt-BR', locale: 'pt_BR', name: 'Português', folder: 'pt-BR/', documents: 'docs/pt-BR', suffix: '.pt-BR', dictionary: portuguese }
];
