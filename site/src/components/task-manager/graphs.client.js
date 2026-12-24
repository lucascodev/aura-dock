import { all } from '../../lib/dom.client.js';

const seconds = 60;

// Each graph moves around its middle. The swing is how much it changes in one second.
const loads = {
  cpu: { middle: 12, swing: 9 },
  ram: { middle: 41, swing: 1 },
  gpu: { middle: 8, swing: 6 },
  net: { middle: 22, swing: 20 }
};

const percent = value => `${Math.round(value)}%`;
const speed = value => `↓ ${Math.round(value * 14)} KB/s`;

const getNext = (last, { middle, swing }) => {
  const next = last + (Math.random() - 0.5) * swing + (middle - last) * 0.15;
  return Math.max(1, Math.min(97, next));
};

const draw = (graph, values) => {
  const points = values.map((value, index) => `${(index * 100 / (seconds - 1)).toFixed(1)},${(48 - value * 0.46).toFixed(1)}`).join(' ');
  graph.querySelector('polyline').setAttribute('points', points);
  graph.querySelector('polygon').setAttribute('points', `${points} 100,50 0,50`);
};

export const createGraphs = win => {
  const graphs = all('.graph', win).map(graph => {
    const load = loads[graph.dataset.graph];
    const values = [load.middle];
    while (values.length < seconds) values.push(getNext(values.at(-1), load));
    return { graph, load, values, format: graph.dataset.graph === 'net' ? speed : percent };
  });

  const advance = () => {
    for (const { graph, load, values, format } of graphs) {
      values.push(getNext(values.at(-1), load));
      values.shift();
      draw(graph, values);
      graph.querySelector('strong').textContent = format(values.at(-1));
    }
  };

  return { advance };
};
