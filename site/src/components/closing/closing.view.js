import { html } from '../../lib/html.js';

export const closing = ({ t }) => html`
<section class="leave">
  <h2>${t('Changed your mind? Close it')}</h2>
  <p>${t('The taskbar, the icons and the windows go back to how they were, because nothing of the system was replaced. There is no account and no telemetry: the internet is used only to look for a new version, when you ask for it. It does not run as administrator: when a setting needs it, Windows asks you first. And you can read all of it, under the MIT license.')}</p>
  <button type="button" data-turn-off>${t('See this page with it closed')}</button>
</section>`;
