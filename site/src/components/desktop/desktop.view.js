import { html } from '../../lib/html.js';
import { art, folderArt, gradients } from '../../lib/icons.js';
import { dock } from '../dock/dock.view.js';
import { files } from '../files/files.view.js';
import { launcher } from '../launcher/launcher.view.js';
import { quickSettings } from '../quick-settings/quick-settings.view.js';
import { readMe } from '../read-me/read-me.view.js';
import { settings } from '../settings/settings.view.js';
import { systemMenu } from '../system-menu/system-menu.view.js';
import { taskManager } from '../task-manager/task-manager.view.js';
import { taskbar } from '../taskbar/taskbar.view.js';
import { terminal } from '../terminal/terminal.view.js';
import { topBar } from '../top-bar/top-bar.view.js';
import { trash } from '../trash/trash.view.js';
import { smallPicture } from '../wallpapers/wallpapers.view.js';
import { createApps } from './apps.js';

const desktopIcons = page => html`
<div class="icons">
  <button type="button" data-app="readme"><i class="sheet">${art('document')}</i><span>${page.t('Read me.txt')}</span></button>
  <button type="button" data-app="files" data-place-of="docs"><i>${folderArt()}</i><span>${page.t('College')}</span></button>
  <button type="button" data-app="files" data-place-of="pictures"><i>${smallPicture(page, 'dunes', { isLazy: false })}</i><span>${page.t('Trip.jpg')}</span></button>
</div>`;

// The part of the page that works like the app.
export const desktop = page => {
  const { t } = page;
  const apps = createApps(t);

  return html`
<div class="desk" role="group" aria-label="${t('Working demo of Aura Dock')}">
  ${gradients()}
  <div class="paper"></div>
  ${topBar(page)}
  ${desktopIcons(page)}
  <div class="stage">
    ${settings(page)}
    ${files(page)}
    ${readMe(page)}
    ${terminal(page)}
    ${taskManager(page, apps)}
    ${trash(page)}
  </div>
  ${launcher(page, apps)}
  ${quickSettings(page)}
  ${systemMenu(page)}
  ${dock(page, apps)}
  ${taskbar()}
  <button type="button" class="back" hidden>${t('Back to where I was')}</button>
  <div class="warmth"></div>
  <div class="dim"></div>
</div>`;
};
