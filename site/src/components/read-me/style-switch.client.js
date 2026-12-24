import { all, pressOnly } from '../../lib/dom.client.js';

export const createStyleSwitch = (root, onChange) => {
  const choices = all('[data-set]', root);

  const set = style => {
    root.dataset.style = style;
    pressOnly(choices, choices.find(choice => choice.dataset.set === style));
    onChange();
  };

  for (const choice of choices) choice.addEventListener('click', () => set(choice.dataset.set));

  return { set, isClosed: () => root.dataset.style === 'off' };
};
