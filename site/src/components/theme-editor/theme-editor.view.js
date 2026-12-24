import { flag, html } from '../../lib/html.js';
import { createApps } from '../desktop/apps.js';
import { wallpaperButtons } from '../wallpapers/wallpapers.view.js';

const createSizes = t => [
  { id: 'size', name: t('Size'), min: 34, max: 64, value: 50 },
  { id: 'peak', name: t('Magnified'), min: 34, max: 96, value: 84 },
  { id: 'round', name: t('Corners'), min: 0, max: 50, value: 24 }
];

// The first option of each group is the one that starts chosen.
const createOptions = t => [
  {
    id: 'look', name: t('Icons'),
    options: [{ id: 'vivid', name: t('Vivid') }, { id: 'single', name: t('One color') }, { id: 'glass', name: t('Glass') }, { id: 'gray', name: t('Gray') }]
  },
  {
    id: 'mark', name: t('Open app'),
    options: [{ id: 'dot', name: t('Dot') }, { id: 'line', name: t('Line') }, { id: 'none', name: t('Nothing') }]
  }
];

const sampleApps = [
  { app: 'files', isOpen: true },
  { app: 'browser', isWide: true, isOpen: true },
  { app: 'mail' },
  { app: 'music', isOpen: true },
  { app: 'photos' },
  { app: 'notes', isWide: true },
  { app: 'calculator', isWide: true }
];

const sizeControl = ({ id, name, min, max, value }) => html`
    <div><label for="${id}">${name}</label><input type="range" id="${id}" min="${min}" max="${max}" value="${value}"><output for="${id}">${value}</output></div>`;

const optionsControl = ({ id, name, options }) => html`
    <fieldset><legend>${name}</legend>${options.map((option, index) => html`
      <label><input type="radio" name="${id}" value="${option.id}"${flag('checked', index === 0)}><span>${option.name}</span></label>`)}
    </fieldset>`;

const sampleButton = ({ name, icon }, { isWide, isOpen }) => {
  const look = [isWide && 'wide', isOpen && 'open'].filter(Boolean).join(' ');
  return html`
      <button type="button" aria-label="${name}"${look && html` class="${look}"`}><span class="tile">${icon}</span></button>`;
};

export const themeEditor = page => {
  const { t } = page;
  const apps = createApps(t);

  return html`
<section class="tune sample" id="theme" data-look="vivid" data-mark="dot">
  <div class="controls">
    <h2>${t('Change how it looks')}</h2>
    <p>${t('The theme editor has colors, sizes, animations, bar, menus and icons. Every change can be undone.')}</p>${createSizes(t).map(sizeControl)}${createOptions(t).map(optionsControl)}
    <button type="button" class="undo" disabled>${t('Undo changes')}</button>
  </div>
  <div class="stand">
    <div class="dock">${sampleApps.map(item => sampleButton(apps[item.app], item))}
    </div>
  </div>
  <div class="papers">
    <p>${t('Pick a wallpaper. This page changes with it.')}</p>
    <div>${wallpaperButtons(page, { hasNames: false })}</div>
  </div>
</section>`;
};
