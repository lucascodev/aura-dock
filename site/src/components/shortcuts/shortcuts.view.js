import { html } from '../../lib/html.js';
import { createKeyboard, createShortcuts } from './shortcuts.data.js';

const key = ({ label, name, app, width, isHeld }) => {
  const size = html`style="flex-grow:${width}"`;
  const content = html`<b>${label}</b><small>${name}</small>`;
  if (app) return html`<button type="button" class="key lit" data-shortcut="${app}" ${size}>${content}</button>`;
  if (name) return html`<span class="key lit" ${size}>${content}</span>`;
  return html`<span class="key${isHeld && ' held'}" aria-hidden="true" ${size}>${label}</span>`;
};

export const shortcuts = ({ t }) => html`
<section class="keys">
  <div class="say">
    <h2>${t('The shortcuts you already know')}</h2>
    <p>${t('They are the ones from Windows, but open the windows of Aura Dock. Pick one to see it. Any of them can go back to Windows.')}</p>
  </div>
  <div class="board">${createKeyboard(t).map(row => html`
    <div>${row.map(key)}</div>`)}
  </div>
  <ul class="shortcuts">${createShortcuts(t).map(({ keys, name, app }) => html`
    <li><button type="button" data-shortcut="${app}"><b>${keys}</b><span>${name}</span></button></li>`)}
  </ul>
</section>`;
