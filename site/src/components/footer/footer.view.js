import { html } from '../../lib/html.js';
import { links } from '../../project.js';

export const footer = ({ language, other, t, asset }) => {
  const pages = [
    { name: t('User guide'), address: links.document(`${language.documents}/user-guide.md`) },
    { name: t('Security and privacy'), address: links.document(`SECURITY${language.suffix}.md`) },
    { name: t('Contribute'), address: links.document(`CONTRIBUTING${language.suffix}.md`) },
    { name: t('MIT license'), address: links.license }
  ];

  return html`
<footer>
  <img src="${asset('logo.svg')}" alt="Aura Dock" width="174" height="36">
  <nav aria-label="Links">${pages.map(({ name, address }) => html`
    <a href="${address}">${name}</a>`)}
    <a href="${other.address}" lang="${other.code}" hreflang="${other.code}">${other.name}</a>
  </nav>
  <p>${t('An independent project by Lucas Reis, with no connection to Apple, Microsoft, the GNOME Foundation or KDE e.V. The names of their products belong to them.')}</p>
</footer>`;
};
