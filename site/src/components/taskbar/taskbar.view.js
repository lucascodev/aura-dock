import { html } from '../../lib/html.js';
import { art, glyph } from '../../lib/icons.js';

// What is left when Aura Dock is closed.
export const taskbar = () => html`
<div class="taskbar" aria-hidden="true">
  <span></span>
  <div>${art('start')}${glyph('search')}${art('folder')}${art('browser')}${art('mail')}${art('music')}</div>
  <span class="clock"></span>
</div>`;
