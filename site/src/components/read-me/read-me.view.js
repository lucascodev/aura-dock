import { html } from '../../lib/html.js';
import { repository } from '../../project.js';
import { appWindow } from '../window/window.view.js';

const createStyles = t => [
  { id: 'mac', name: 'macOS' },
  { id: 'gnome', name: 'GNOME' },
  { id: 'kde', name: 'KDE' },
  { id: 'off', name: t('Closed') }
];

// The first window has the text that presents the page.
export const readMe = page => {
  const { t } = page;
  return appWindow(page, { app: 'readme', name: t('Read me'), isHidden: false }, html`
  <div class="grip strip"><b>${t('Read me')}</b></div>
  <div class="letter">
    <h1>${t('Windows, your way.')}</h1>
    <p>${t('Aura Dock puts a dock, a top bar and its own apps on Windows 11, inspired by macOS, GNOME and KDE. Close it, and Windows is back as it was.')}</p>
    <div class="actions"><a class="go" href="#install">${t('Install for free')}</a><a href="${repository}">${t('See the code')}</a></div>
    <div class="try">
      <span id="try">${t('This page works like the app. Try it as:')}</span>
      <div class="switch" role="group" aria-labelledby="try">${createStyles(t).map(({ id, name }) => html`
        <button type="button" data-set="${id}" aria-pressed="${id === 'mac'}">${name}</button>`)}
      </div>
    </div>
  </div>`);
};
