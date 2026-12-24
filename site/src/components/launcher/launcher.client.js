import { all, plain } from '../../lib/dom.client.js';

const hasMouse = matchMedia('(hover: hover)');

export const createLauncher = launcher => {
  const search = launcher.querySelector('input');
  const items = all('li', launcher);
  const categories = all('.filters button', launcher);

  const filter = (category = '') => {
    const query = plain(search.value);
    for (const item of items) {
      item.hidden = !plain(item.textContent).includes(query) || Boolean(category && item.dataset.category !== category);
      item.classList.remove('first');
    }
    const first = items.find(item => !item.hidden);
    if (query) first?.classList.add('first');
    launcher.querySelector('[data-none]').hidden = Boolean(first);
    for (const button of categories) button.setAttribute('aria-pressed', button.dataset.category === category);
  };

  const toggle = (isShown = launcher.hidden) => {
    launcher.hidden = !isShown;
    search.value = '';
    filter();
    if (isShown && hasMouse.matches) search.focus({ preventScroll: true });
  };

  search.addEventListener('input', () => filter());
  search.addEventListener('keydown', event => {
    if (event.key === 'Enter') launcher.querySelector('li.first button')?.click();
  });
  for (const button of categories) button.addEventListener('click', () => {
    search.value = '';
    filter(button.dataset.category);
  });
  launcher.addEventListener('click', event => {
    if (!event.target.closest('button, input')) toggle(false);
  });

  return { toggle, close: () => toggle(false) };
};
