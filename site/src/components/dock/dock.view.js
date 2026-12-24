import { flag, html } from '../../lib/html.js';

const pinned = [
  { app: 'files' },
  { app: 'apps' },
  { app: 'browser', isRunning: true },
  { app: 'mail', isWide: true },
  { app: 'code', isWide: true },
  { app: 'music', isWide: true, isRunning: true },
  { app: 'terminal' },
  { app: 'settings' },
  { app: 'tasks', isTemporary: true }
];

// "Wide" leaves the dock when the screen is narrow, and "temporary" appears only while its window is open.
const dockButton = (apps, { app, isWide, isRunning, isTemporary }) => html`
  <button type="button" data-app="${app}" aria-label="${apps[app].name}"${isWide && html` class="wide"`}${flag('data-running', isRunning)}${flag('data-temporary', isTemporary)}${flag('hidden', isTemporary)}><span class="tile">${apps[app].icon}</span></button>`;

export const dock = (page, apps) => html`
<div class="dock">${pinned.map(item => dockButton(apps, item))}
  <hr>${dockButton(apps, { app: 'trash' })}
</div>`;
