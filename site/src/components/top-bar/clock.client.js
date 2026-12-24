import { all } from '../../lib/dom.client.js';

const narrowScreen = 680;
const refreshTime = 10_000;

export const setUpClocks = root => {
  const clocks = all('.clock', root);
  const time = new Intl.DateTimeFormat(root.lang, { hour: '2-digit', minute: '2-digit', hour12: false });
  const day = new Intl.DateTimeFormat(root.lang, { weekday: 'short', day: 'numeric', month: 'short' });
  const date = new Intl.DateTimeFormat(root.lang);

  const show = () => {
    const now = new Date();
    const text = innerWidth <= narrowScreen ? time.format(now) : `${day.format(now).replace(/[.,]/g, '')}  ${time.format(now)}`;
    const lines = `${time.format(now)}\n${date.format(now)}`;
    for (const clock of clocks) clock.textContent = clock.dataset.lines === undefined ? text : lines;
  };

  show();
  setInterval(show, refreshTime);
};
