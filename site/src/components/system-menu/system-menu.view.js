import { html } from '../../lib/html.js';

export const systemMenu = ({ t }) => html`
<div class="pop menu" data-panel-of="system" hidden>
  <button type="button" data-open-page="general">${t('About this PC')}</button>
  <hr>
  <button type="button" data-app="settings">${t('Settings…')}</button>
  <button type="button" data-to="#theme">${t('Aura Dock settings')}</button>
  <hr>
  <button type="button" data-app="tasks">${t('Task Manager')}<kbd>Ctrl+Shift+Esc</kbd></button>
  <hr>
  <button type="button" data-close-all>${t('Close Aura Dock')}</button>
</div>`;
