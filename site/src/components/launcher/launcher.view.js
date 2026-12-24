import { html } from '../../lib/html.js';

const shown = ['settings', 'look', 'files', 'browser', 'mail', 'music', 'calculator', 'code', 'photos', 'notes', 'tasks', 'trash', 'wallpapers', 'terminal'];

const createCategories = t => [
  { id: '', name: t('All') },
  { id: 'development', name: t('Development') },
  { id: 'creation', name: t('Creation') },
  { id: 'office', name: t('Office') },
  { id: 'internet', name: 'Internet' },
  { id: 'system', name: t('System') }
];

export const launcher = ({ t }, apps) => html`
<div class="launcher" hidden>
  <input type="search" id="find" aria-label="${t('Search apps')}" placeholder="${t('Search apps')}" autocomplete="off">
  <div class="filters" role="group" aria-label="${t('Categories')}">${createCategories(t).map(({ id, name }) => html`
    <button type="button" class="pill" data-category="${id}" aria-pressed="${id === ''}">${name}</button>`)}
  </div>
  <ul>${shown.map(app => html`
    <li data-category="${apps[app].category}"><button type="button" data-app="${app}"><span class="tile">${apps[app].icon}</span><span>${apps[app].name}</span></button></li>`)}
  </ul>
  <p hidden data-none>${t('No app here')}</p>
</div>`;
