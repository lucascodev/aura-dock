import { all } from '../../lib/dom.client.js';

// A click picks a file. A folder that opens is not picked, because the click already leaves it.
export const makePickable = parent => {
  for (const item of all('.it', parent)) item.addEventListener('click', () => {
    for (const other of all('.it', item.parentElement)) other.classList.toggle('picked', other === item && !item.dataset.go);
  });
};
