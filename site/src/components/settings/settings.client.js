import { all, markCurrent, plain, pressOnly } from '../../lib/dom.client.js';

export const createSettings = win => {
  const buttons = all('.place', win);
  const pages = new Map(all('.page', win).map(page => [page.dataset.panel, page]));

  const showPage = name => {
    const button = buttons.find(item => item.dataset.page === name);
    for (const [id, page] of pages) page.hidden = id !== name;
    markCurrent(buttons, button);
    win.querySelector('.where').textContent = button.lastElementChild.textContent;
  };

  for (const button of buttons) button.addEventListener('click', () => showPage(button.dataset.page));

  // The search also finds what is inside each page.
  win.querySelector('[data-find-page]').addEventListener('input', event => {
    const query = plain(event.target.value);
    for (const button of buttons) {
      button.hidden = !plain(button.textContent + pages.get(button.dataset.page).textContent).includes(query);
    }
  });

  for (const group of all('[data-choices]', win)) group.addEventListener('click', event => {
    const chosen = event.target.closest('button');
    if (chosen) pressOnly(group.children, chosen);
  });

  return { showPage };
};
