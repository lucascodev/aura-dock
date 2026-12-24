import { all } from '../../lib/dom.client.js';

const goTo = target => document.querySelector(target).scrollIntoView({ block: 'start' });

// Everything in the page that opens an app, a folder or a page of the settings.
export const createAppOpener = ({ desk, windows, popovers, launcher, dock, files, settings }) => {
  const openSettingsPage = name => {
    popovers.close();
    launcher.close();
    settings.showPage(name);
    windows.show('settings');
  };

  const openFolder = place => {
    files.visit(place);
    windows.show('files');
  };

  // These do not have a window of their own.
  const others = {
    apps: () => launcher.toggle(),
    wallpapers: () => openSettingsPage('walls'),
    look: () => goTo('#theme')
  };

  // Only the dock puts away the app that is in front. The menu always opens.
  const open = (app, { canHide = false } = {}) => {
    popovers.close();
    if (app !== 'apps') launcher.close();
    if (others[app]) others[app]();
    else if (!windows.has(app)) dock.hop(app);
    else if (canHide && windows.isInFront(app)) windows.hide(app);
    else windows.show(app);
  };

  for (const button of all('button[data-app]', desk)) button.addEventListener('click', () => {
    if (button.dataset.placeOf) openFolder(button.dataset.placeOf);
    else open(button.dataset.app, { canHide: Boolean(button.closest('.dock')) });
  });
  for (const button of all('[data-open-page]', desk)) button.addEventListener('click', () => openSettingsPage(button.dataset.openPage));
  for (const button of all('[data-to]', desk)) button.addEventListener('click', () => {
    popovers.close();
    goTo(button.dataset.to);
  });

  return { open };
};
