import { all } from '../../lib/dom.client.js';

// A shortcut shows its window, and never closes it, even when it is already open.
export const setUpShortcuts = ({ section, desk, windows, popovers, launcher, opener, styles, visitDesktop }) => {
  const actions = {
    apps: () => launcher.toggle(true),
    quick: () => desk.querySelector('.pair').click()
  };

  for (const key of all('[data-shortcut]', section)) key.addEventListener('click', () => {
    const app = key.dataset.shortcut;
    if (styles.isClosed()) styles.set('mac');
    popovers.close();
    if (actions[app]) actions[app]();
    else if (!windows.isInFront(app)) opener.open(app);
    visitDesktop();
  });
};
