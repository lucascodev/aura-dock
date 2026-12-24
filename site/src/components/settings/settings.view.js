import { flag, html } from '../../lib/html.js';
import { glyph } from '../../lib/icons.js';
import { wallpaperButtons } from '../wallpapers/wallpapers.view.js';
import { appWindow } from '../window/window.view.js';
import { createSettingsPages, firstPage } from './settings.data.js';
import { settingsRow } from './settings-row.view.js';

const pageButton = ({ id, name, icon, color }) => html`
        <button type="button" class="place" data-page="${id}"${id === firstPage && html` aria-current="true"`}><span class="chip" style="--c:${color}">${glyph(icon)}</span><span>${name}</span></button>`;

const settingsGroup = ({ name, rows }, id) => html`${name && html`
      <h4>${name}</h4>`}
      <div class="card">${rows.map((row, index) => settingsRow(row, `${id}-${index}`))}
      </div>`;

const settingsPage = (page, { id, groups, hasWallpapers }) => html`
    <div class="page" data-panel="${id}"${flag('hidden', id !== firstPage)}>${hasWallpapers
      ? html`<div class="walls">${wallpaperButtons(page, { hasNames: true })}</div>`
      : groups.map((group, index) => settingsGroup(group, `${id}-${index}`))}
    </div>`;

export const settings = page => {
  const { t } = page;
  const pages = createSettingsPages(t);

  return appWindow(page, { app: 'settings', name: t('Settings'), canMaximize: false }, html`
  <div class="split">
    <aside class="side">
      <div class="grip strip"><b class="only-gnome only-kde">${t('Settings')}</b></div>
      <input type="search" class="field" data-find-page placeholder="${t('Search')}" aria-label="${t('Search settings')}">
      <div class="account only-mac"><span>${glyph('person')}</span><div><b>${t('Your name')}</b><small>${t('Microsoft account')}</small></div></div>
      <nav aria-label="${t('Pages')}">${pages.map(pageButton)}
      </nav>
    </aside>
    <div class="main">
      <div class="grip toolbar"><strong class="where">${pages.find(({ id }) => id === firstPage).name}</strong></div>${pages.map(item => settingsPage(page, item))}
    </div>
  </div>`);
};
