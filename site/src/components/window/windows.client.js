import { all } from '../../lib/dom.client.js';
import { makeDraggable } from './drag.client.js';

const level = win => Number(win.style.zIndex);

// "onChange" receives the window in front, or nothing when all are closed.
export const createWindows = ({ stage, getTarget, onChange }) => {
  const windows = new Map(all('.win', stage).map(win => [win.dataset.app, win]));
  let highest = 10;

  const isOpen = app => Boolean(windows.get(app) && !windows.get(app).hidden);
  const getFront = () => [...windows.values()].filter(win => !win.hidden).sort((a, b) => level(b) - level(a))[0];
  const announce = () => onChange(getFront());

  const bring = app => {
    windows.get(app).style.zIndex = ++highest;
    announce();
  };

  // Minimizing goes towards the icon of the app, as in the real one.
  const aim = app => {
    const win = windows.get(app);
    const target = getTarget(app).getBoundingClientRect();
    const area = stage.getBoundingClientRect();
    win.style.setProperty('--ox', `${target.left + target.width / 2 - area.left - win.offsetLeft}px`);
    win.style.setProperty('--oy', `${target.top - area.top - win.offsetTop}px`);
  };

  const hide = app => {
    aim(app);
    windows.get(app).hidden = true;
    announce();
  };

  const show = app => {
    if (!isOpen(app)) aim(app);
    windows.get(app).hidden = false;
    bring(app);
  };

  // The second time, the windows come back in the order they were.
  let setAside = [];
  const toggleDesktop = () => {
    const open = [...windows.keys()].filter(isOpen).sort((a, b) => level(windows.get(a)) - level(windows.get(b)));
    if (open.length === 0) return setAside.forEach(show);
    setAside = open;
    open.forEach(hide);
  };

  for (const [app, win] of windows) {
    const { zIndex } = getComputedStyle(win);
    win.style.zIndex = zIndex === 'auto' ? 0 : zIndex;
    win.addEventListener('pointerdown', () => bring(app));
    win.querySelector('.close').addEventListener('click', () => hide(app));
    win.querySelector('.mini').addEventListener('click', () => hide(app));
    win.querySelector('.zoom')?.addEventListener('click', () => win.classList.toggle('full'));
    makeDraggable(win, stage);
  }

  return {
    has: app => windows.has(app),
    get: app => windows.get(app),
    isInFront: app => getFront() === windows.get(app),
    isOpen, show, hide, toggleDesktop, announce
  };
};
