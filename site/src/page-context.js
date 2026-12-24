import { html } from './lib/html.js';
import { createTranslator } from './lib/translator.js';
import { languages } from './languages/languages.js';

// What every component receives: the language and where the files are, seen from the page.
export const createPageContext = language => {
  const { translate, getProblems } = createTranslator(language.dictionary);
  const root = language.folder ? '../' : './';
  const other = languages.find(item => item !== language);
  const format = new Intl.NumberFormat(language.code, { maximumFractionDigits: 1 });
  const formatOne = new Intl.NumberFormat(language.code, { minimumFractionDigits: 1, maximumFractionDigits: 1 });

  return {
    language,
    other: { ...other, address: `${root}${other.folder}index.html` },
    t: translate,
    asset: path => `${root}${path}`,
    number: value => format.format(value),
    decimal: value => formatOne.format(value),
    // The part of the text between brackets becomes the link.
    linkIn: (text, address) => {
      const [, before, label, after] = text.match(/^(.*?)\[(.+?)\](.*)$/s);
      return html`${before}<a href="${address}">${label}</a>${after}`;
    },
    getProblems
  };
};
