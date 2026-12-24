import { all } from '../../lib/dom.client.js';

const read = control => {
  if (control.type === 'checkbox') return control.checked;
  if (control.type === 'range') return Number(control.value);
  return control.getAttribute('aria-pressed') === 'true';
};

const write = (control, value) => {
  if (control.type === 'checkbox') control.checked = value;
  else if (control.type === 'range') control.value = value;
  else {
    control.setAttribute('aria-pressed', value);
    control.querySelector('small').textContent = value ? control.dataset.yes : control.dataset.no;
  }
};

// The same setting can be in the quick settings and in a page of the settings.
export const setUpSyncedSettings = desk => {
  const controls = all('[data-sync]', desk);
  const outputs = all('.row output', desk);
  const state = Object.fromEntries(controls.map(control => [control.dataset.sync, read(control)]));

  const apply = () => {
    desk.style.setProperty('--dark', (100 - state.bright) / 180 - 0.11);
    desk.style.setProperty('--warm', state.night ? state.warm / 100 : 0);
    desk.classList.toggle('light', !state.dark);
    desk.classList.toggle('solid', !state.clear);
    for (const control of controls) write(control, state[control.dataset.sync]);
    for (const output of outputs) output.value = document.getElementById(output.htmlFor).value + output.dataset.unit;
  };

  desk.addEventListener('input', event => {
    const { sync } = event.target.dataset;
    if (sync) state[sync] = read(event.target);
    apply();
  });
  for (const button of controls.filter(control => control.matches('button'))) button.addEventListener('click', () => {
    state[button.dataset.sync] = !state[button.dataset.sync];
    apply();
  });
  apply();
};
