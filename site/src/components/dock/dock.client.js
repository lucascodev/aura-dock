import { all } from '../../lib/dom.client.js';
import { createDockMagnifier } from './dock-magnifier.client.js';

const sizes = { size: 50, peak: 84 };
const narrowScreen = 640;
const hopTime = 1700;

export const createDock = (dock, root) => {
  const icons = all('button', dock);
  const find = app => icons.find(icon => icon.dataset.app === app);
  const { settle } = createDockMagnifier(dock, () => root.dataset.style === 'mac' && innerWidth > narrowScreen && sizes);

  // The apps that this page does not have only answer the click.
  const hop = app => {
    const icon = find(app);
    if (!icon) return;
    icon.classList.add('hop');
    setTimeout(() => icon.classList.remove('hop'), hopTime);
  };

  // An app without a window in the page keeps the mark that came with it.
  const mark = windows => {
    for (const icon of icons) {
      const { app, running, temporary } = icon.dataset;
      const isRunning = windows.has(app) ? windows.isOpen(app) : running !== undefined;
      icon.classList.toggle('open', isRunning);
      if (temporary !== undefined) icon.hidden = !isRunning;
    }
  };

  const getTarget = app => {
    const icon = find(app);
    // Not every style shows the same icons.
    return icon?.offsetParent ? icon : dock;
  };

  return { settle, hop, mark, getTarget };
};
