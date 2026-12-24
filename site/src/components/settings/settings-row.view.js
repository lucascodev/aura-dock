import { flag, html } from '../../lib/html.js';

const synced = sync => sync && html` data-sync="${sync}"`;

const rows = {
  value: ({ name, text }) => html`
          <div class="line"><div>${name}</div><span class="value">${text}</span></div>`,

  toggle: ({ name, note, isOn, sync }, id) => html`
          <div class="line"><div><label for="${id}">${name}</label>${note && html`<small>${note}</small>`}</div><input type="checkbox" class="switchbox" id="${id}"${flag('checked', isOn)}${synced(sync)}></div>`,

  slider: ({ name, start, min, max, unit, sync }, id) => html`
          <div class="line"><div><label for="${id}">${name}</label></div><output for="${id}" data-unit="${unit}">${start}${unit}</output></div>
          <input type="range" id="${id}" min="${min}" max="${max}" value="${start}"${synced(sync)}>`,

  choices: ({ name, options, chosen }) => html`
          <div class="line"><div>${name}</div></div>
          <div class="choices" data-choices>${options.map(option => html`
            <button type="button" class="pill" aria-pressed="${option === chosen}">${option}</button>`)}
          </div>`
};

export const settingsRow = (row, id) => html`
        <div class="row">${rows[row.kind](row, id)}
        </div>`;
