import { flag, html } from '../../lib/html.js';
import { glyph } from '../../lib/icons.js';
import { fileGrid } from '../file-grid/file-grid.view.js';
import { appWindow, searchField } from '../window/window.view.js';
import { createPlaceGroups, createPlaces } from './places.data.js';

const firstPlace = 'home';

const placeButton = ({ id, name, icon }) => html`
      <button type="button" class="place" data-go="${id}"${id === firstPlace && html` aria-current="true"`}>${glyph(icon)}<span>${name}</span></button>`;

const toolButton = (attribute, label, icon, isDisabled) =>
  html`<button type="button" class="tool" ${attribute}${flag('disabled', isDisabled)} aria-label="${label}">${glyph(icon)}</button>`;

export const files = page => {
  const { t } = page;
  const places = createPlaces(page);
  const byId = new Map(places.map(place => [place.id, place]));
  const first = byId.get(firstPlace);

  return appWindow(page, { app: 'files', name: t('Files'), isHidden: false }, html`
  <div class="split">
    <aside class="side">
      <div class="grip strip"><b class="only-gnome only-kde">${t('Files')}</b></div>
      <nav aria-label="${t('Places')}">${createPlaceGroups(t).map(group => html`
      <h4>${group.name}</h4>${group.places.map(id => placeButton(byId.get(id)))}`)}
      </nav>
    </aside>
    <div class="main">
      <div class="grip toolbar">
        ${toolButton('data-back', t('Back'), 'back', true)}
        ${toolButton('data-forward', t('Forward'), 'forward', true)}
        <strong class="where">${first.name}</strong>
        ${toolButton('data-view', t('Switch grid and list'), 'grid')}
        <span class="deco">${['new-folder', 'sort', 'plug', 'more'].map(icon => html`<span class="tool">${glyph(icon)}</span>`)}</span>
        ${searchField(t('Search this folder'), 'data-filter', 'round')}
      </div>
      ${places.map(place => fileGrid(place.items, { ...place, isHidden: place !== first }))}
      <div class="foot"><span class="trail">${first.trail}</span><span class="count" data-one="${t('item')}" data-many="${t('items')}"></span></div>
    </div>
  </div>`);
};
