import { all } from '../../lib/dom.client.js';
import { createDockMagnifier } from '../dock/dock-magnifier.client.js';

// The slider goes to 50, and the corner of an icon to a little less than half of it.
const cornerRatio = 0.91;

export const setUpThemeEditor = sample => {
  const controls = sample.querySelector('.controls');
  const undo = controls.querySelector('.undo');
  const inputs = all('input', controls);
  const sliders = inputs.filter(input => input.type === 'range');
  const getValue = id => Number(sliders.find(input => input.id === id).value);

  const magnifier = createDockMagnifier(sample.querySelector('.dock'), () => {
    const size = getValue('size');
    return { size, peak: Math.max(size, getValue('peak')) };
  });

  const apply = () => {
    sample.style.setProperty('--size', `${getValue('size')}px`);
    sample.style.setProperty('--round', `${getValue('round') * cornerRatio}px`);
    for (const input of sliders) input.nextElementSibling.value = input.value;
    for (const input of inputs.filter(({ checked }) => checked)) sample.dataset[input.name] = input.value;
  };

  controls.addEventListener('input', event => {
    apply();
    if (event.target.id === 'peak') magnifier.preview();
    else magnifier.settle();
    undo.disabled = false;
  });

  undo.addEventListener('click', () => {
    for (const input of inputs) {
      input.value = input.defaultValue;
      input.checked = input.defaultChecked;
    }
    apply();
    magnifier.settle();
    undo.disabled = true;
  });

  apply();
};
