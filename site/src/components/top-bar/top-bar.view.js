import { html } from '../../lib/html.js';
import { glyph } from '../../lib/icons.js';
import { repository } from '../../project.js';

export const topBar = ({ t, other }) => html`
<div class="bar">
  <div>
    <button type="button" class="only-mac" data-pop="system" aria-expanded="false" aria-label="${t('System menu')}">${glyph('windows-mark')}</button>
    <b class="active only-mac">Aura Dock</b>
    <nav aria-label="${t('Page')}">
      <a class="far" href="#what">${t('What it has')}</a>
      <a class="far" href="#theme">${t('Look')}</a>
      <a href="#install">${t('Install')}</a>
      <a class="far" href="${repository}">GitHub</a>
      <a href="${other.address}" lang="${other.code}" hreflang="${other.code}">${other.name}</a>
    </nav>
    <button type="button" class="only-gnome" data-app="apps" aria-label="${t('Activities')}"><span class="pillmark"></span></button>
  </div>
  <span class="clock only-gnome"></span>
  <div>
    <span class="deco tray only-mac only-kde">${glyph('cloud')}${glyph('music-note')}</span>
    <button type="button" data-pop="quick" aria-expanded="false" class="pair" aria-label="${t('Network and sound')}">${glyph('volume')}${glyph('computer')}</button>
    <button type="button" class="only-mac" data-app="apps" aria-label="${t('Search')}">${glyph('search')}</button>
    <button type="button" class="only-mac" data-pop="quick" aria-expanded="false" aria-label="${t('Quick settings')}">${glyph('sliders')}</button>
    <span class="clock only-mac"></span>
    <span class="clock only-kde" data-lines></span>
    <button type="button" class="only-kde" data-show-desktop aria-label="${t('Show the desktop')}">${glyph('screen')}</button>
  </div>
</div>`;
