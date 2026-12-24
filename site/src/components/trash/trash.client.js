import { all } from '../../lib/dom.client.js';
import { makePickable } from '../file-grid/file-grid.client.js';

// The first drawings of the icon are the papers inside the bin.
const papersInIcon = 3;

export const setUpTrash = (win, desk) => {
  makePickable(win);

  win.querySelector('[data-clear]').addEventListener('click', event => {
    const text = win.querySelector('[data-bin]');
    win.querySelector('.grid').replaceChildren();
    text.textContent = text.dataset.empty;
    event.target.disabled = true;
    for (const icon of all('button[data-app=trash] .art', desk)) {
      for (const paper of [...icon.children].slice(0, papersInIcon)) paper.remove();
    }
  });
};
