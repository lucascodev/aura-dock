import { createDock } from '../dock/dock.client.js';
import { createFiles } from '../files/files.client.js';
import { createLauncher } from '../launcher/launcher.client.js';
import { createPopovers } from '../popover/popovers.client.js';
import { createStyleSwitch } from '../read-me/style-switch.client.js';
import { createSettings } from '../settings/settings.client.js';
import { setUpTaskManager } from '../task-manager/task-manager.client.js';
import { setUpTerminal } from '../terminal/terminal.client.js';
import { setUpTrash } from '../trash/trash.client.js';
import { createWindows } from '../window/windows.client.js';
import { createAppOpener } from './app-opener.client.js';
import { createDesktopVisit } from './desktop-visit.client.js';
import { setUpSyncedSettings } from './synced-settings.client.js';

const narrowScreen = 640;

// Puts the parts of the desktop together. What it returns is for the sections below it.
export const createDesktop = (desk, root) => {
  const activeName = desk.querySelector('.bar .active');
  const noWindow = activeName.textContent;

  const dock = createDock(desk.querySelector('.dock'), root);
  const popovers = createPopovers(desk);
  const launcher = createLauncher(desk.querySelector('.launcher'));
  const windows = createWindows({
    stage: desk.querySelector('.stage'),
    getTarget: dock.getTarget,
    onChange: front => {
      activeName.textContent = front?.dataset.name ?? noWindow;
      dock.mark(windows);
    }
  });
  const files = createFiles(windows.get('files'));
  const settings = createSettings(windows.get('settings'));
  const opener = createAppOpener({ desk, windows, popovers, launcher, dock, files, settings });
  const styles = createStyleSwitch(root, () => {
    popovers.close();
    launcher.close();
    dock.settle();
  });

  setUpTerminal(windows.get('terminal'));
  setUpTaskManager(windows.get('tasks'));
  setUpTrash(windows.get('trash'), desk);
  setUpSyncedSettings(desk);

  desk.querySelector('[data-show-desktop]').addEventListener('click', windows.toggleDesktop);
  desk.querySelector('[data-close-all]').addEventListener('click', () => styles.set('off'));
  // The menu of KDE does not cover the screen, so a click beside it also closes it.
  desk.addEventListener('pointerdown', event => {
    if (!event.target.closest('.launcher, [data-app=apps]')) launcher.close();
  });
  desk.addEventListener('keydown', event => {
    if (event.key !== 'Escape') return;
    popovers.close();
    launcher.close();
  });

  if (innerWidth <= narrowScreen) windows.get('files').hidden = true;
  windows.announce();

  return { windows, popovers, launcher, opener, styles, visitDesktop: createDesktopVisit(desk.querySelector('.back')) };
};
