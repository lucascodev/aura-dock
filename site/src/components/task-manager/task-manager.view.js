import { html } from '../../lib/html.js';
import { appWindow, searchField, windowHead } from '../window/window.view.js';

const createGraphs = ({ t, decimal }) => [
  { id: 'cpu', name: t('Processor'), value: '12%', detail: '16 threads' },
  { id: 'ram', name: t('Memory'), value: '41%', detail: `${decimal(13.1)} GB ${t('of')} 32 GB` },
  { id: 'gpu', name: t('Graphics card'), value: '8%', detail: `${decimal(1.4)} GB ${t('in use')}` },
  { id: 'net', name: 'Internet', value: '↓ 320 KB/s', detail: '↑ 24 KB/s, Ethernet' }
];

const createTasks = ({ decimal }) => [
  { app: 'browser', processor: decimal(6.2), memory: `${decimal(1.1)} GB` },
  { app: 'code', processor: decimal(3.4), memory: '842 MB' },
  { app: 'music', processor: decimal(0.8), memory: '214 MB' },
  { app: 'terminal', processor: decimal(0.3), memory: '96 MB' },
  { app: 'files', processor: decimal(0.2), memory: '88 MB' },
  { app: 'notes', processor: decimal(0), memory: '46 MB' }
];

// The lines are drawn by the client, one time each second.
const graph = ({ id, name, value, detail }) => html`
    <div class="graph" data-graph="${id}"><b>${name}</b><strong>${value}</strong><small>${detail}</small><svg viewBox="0 0 100 50" preserveAspectRatio="none" aria-hidden="true"><polygon/><polyline vector-effect="non-scaling-stroke"/></svg></div>`;

const taskRow = (apps, { app, processor, memory }) => html`
    <button type="button" class="task" aria-pressed="false">${apps[app].icon}<span>${apps[app].name}</span><span>${processor}%</span><span>${memory}</span></button>`;

export const taskManager = (page, apps) => {
  const { t } = page;

  return appWindow(page, { app: 'tasks', name: t('Task Manager'), canMaximize: false }, html`
  ${windowHead(t('Task Manager'), html`<span class="deco"><span class="pill on">${t('Open apps')}</span><span class="pill">${t('Everything')}</span></span>${searchField(t('Search process'), 'data-find-task')}`)}
  <div class="graphs">${createGraphs(page).map(graph)}
  </div>
  <div class="cols"><span>${t('Name')}</span><span>CPU</span><span>${t('Memory')}</span></div>
  <div class="rows">${createTasks(page).map(task => taskRow(apps, task))}
  </div>
  <div class="end"><span data-total="${t('shown, 214 processes in total')}"></span><button type="button" class="pill on" data-end disabled>${t('End')}</button></div>`);
};
