import { all } from '../../lib/dom.client.js';

// The page takes its colors from the wallpaper.
export const setUpWallpapers = root => {
  const buttons = all('[data-wall]', root);

  for (const button of buttons) button.addEventListener('click', () => {
    const { wall, ground } = button.dataset;
    root.style.setProperty('--wall', `url("${new URL(wall, document.baseURI)}")`);
    root.style.setProperty('--ground', ground);
    for (const other of buttons) other.setAttribute('aria-pressed', other.dataset.wall === wall);
  });
};
