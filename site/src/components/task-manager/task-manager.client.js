import { all, plain, pressOnly } from '../../lib/dom.client.js';
import { createGraphs } from './graphs.client.js';

export const setUpTaskManager = win => {
  const end = win.querySelector('[data-end]');
  const total = win.querySelector('[data-total]');
  const search = win.querySelector('[data-find-task]');
  const graphs = createGraphs(win);
  const getChosen = () => win.querySelector('.task[aria-pressed=true]');

  const show = () => {
    const query = plain(search.value);
    const rows = all('.task', win);
    for (const row of rows) row.hidden = !plain(row.textContent).includes(query);
    total.textContent = `${rows.filter(row => !row.hidden).length} ${total.dataset.total}`;
    end.disabled = !getChosen();
  };

  for (const row of all('.task', win)) row.addEventListener('click', () => {
    pressOnly(all('.task', win), row);
    show();
  });
  end.addEventListener('click', () => {
    getChosen().remove();
    show();
  });
  search.addEventListener('input', show);
  show();
  graphs.advance();
  setInterval(() => { if (!win.hidden && !document.hidden) graphs.advance(); }, 1000);
};
