import { flag, html } from '../../lib/html.js';
import { glyph } from '../../lib/icons.js';

const headerButton = (kind, label, ...icons) => html`<button type="button" class="${kind}" aria-label="${label}">${icons.map(glyph)}</button>`;

// The frame that every window shares. The buttons change with the style, only by CSS.
export const appWindow = ({ t }, { app, look = app, name, isHidden = true, canMaximize = true }, content) => html`
<section class="win ${look}" data-app="${app}" data-name="${name}" aria-label="${name}"${flag('hidden', isHidden)}>
  <div class="lights">
    ${headerButton('close', t('Close'), 'window-close')}
    ${headerButton('mini', t('Minimize'), 'window-minimize', 'window-down')}
    ${canMaximize && headerButton('zoom', t('Maximize'), 'window-maximize', 'window-up')}
  </div>
  ${content}
</section>`;

export const windowHead = (title, tools) => html`<div class="grip glass-head"><strong>${title}</strong>${tools}</div>`;

export const searchField = (label, attribute, look = 'field') =>
  html`<input type="search" class="${look}" ${attribute} placeholder="${label}" aria-label="${label}">`;
