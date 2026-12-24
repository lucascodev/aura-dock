import { all } from '../../lib/dom.client.js';

// The panels that open from the top bar. Only one stays open.
export const createPopovers = desk => {
  const panels = all('[data-panel-of]', desk);
  const buttons = all('[data-pop]', desk);

  const close = () => {
    for (const panel of panels) panel.hidden = true;
    for (const button of buttons) button.setAttribute('aria-expanded', false);
  };

  for (const button of buttons) button.addEventListener('click', () => {
    const panel = panels.find(item => item.dataset.panelOf === button.dataset.pop);
    const isShown = panel.hidden;
    close();
    panel.hidden = !isShown;
    button.setAttribute('aria-expanded', isShown);
  });

  desk.addEventListener('pointerdown', event => {
    if (!event.target.closest('.pop, .bar')) close();
  });

  return { close };
};
