import { all, pressOnly } from '../../lib/dom.client.js';

export const setUpTerminal = win => {
  const tabs = all('.tab', win);
  const screens = all('.screen', win);

  for (const tab of tabs) tab.addEventListener('click', () => {
    const shown = screens.find(screen => screen.dataset.screen === tab.dataset.tab);
    pressOnly(tabs, tab);
    for (const screen of screens) screen.hidden = screen !== shown;
    win.querySelector('.status [data-folder]').textContent = shown.dataset.folder;
    win.querySelector('.status [data-git]').textContent = shown.dataset.git;
  });
};
