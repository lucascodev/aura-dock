import { all, markCurrent, plain } from '../../lib/dom.client.js';
import { makePickable } from '../file-grid/file-grid.client.js';

export const createFiles = win => {
  const find = selector => win.querySelector(selector);
  const [back, forward, filter, counter] = ['[data-back]', '[data-forward]', '[data-filter]', '.count'].map(find);
  const grids = all('.grid', win);
  const places = all('.place', win);
  const history = [grids.find(grid => !grid.hidden).dataset.place];
  let step = 0;

  const filterItems = grid => {
    const query = plain(filter.value);
    const items = all('.it', grid);
    for (const item of items) item.hidden = !plain(item.querySelector('b').textContent).includes(query);
    return items.filter(item => !item.hidden).length;
  };

  const show = () => {
    const place = history[step];
    const shown = grids.find(grid => grid.dataset.place === place);
    for (const grid of grids) grid.hidden = grid !== shown;
    markCurrent(places, places.find(item => item.dataset.go === place));

    const count = filterItems(shown);
    find('.where').textContent = shown.dataset.title;
    find('.trail').textContent = shown.dataset.trail;
    counter.textContent = `${count} ${count === 1 ? counter.dataset.one : counter.dataset.many}`;
    back.disabled = step === 0;
    forward.disabled = step === history.length - 1;
  };

  const move = steps => {
    step += steps;
    show();
  };

  const visit = place => {
    if (history[step] !== place) history.splice(++step, Infinity, place);
    filter.value = '';
    show();
  };

  back.addEventListener('click', () => move(-1));
  forward.addEventListener('click', () => move(1));
  filter.addEventListener('input', show);
  find('[data-view]').addEventListener('click', () => win.classList.toggle('as-list'));
  for (const item of all('[data-go]', win)) item.addEventListener('click', () => visit(item.dataset.go));
  makePickable(win);
  show();

  return { visit };
};
