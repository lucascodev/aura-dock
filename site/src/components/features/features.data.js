import { html } from '../../lib/html.js';
import { art, artOfBoth, glyph } from '../../lib/icons.js';
import { smallPicture } from '../wallpapers/wallpapers.view.js';

const loadLine = 'M0 32L6 30L12 33L18 26L24 29L30 20L36 24L42 12L48 18L54 15L60 25L66 22L72 30L78 24L84 27L90 17L100 21';

// The glimpse is the small drawing beside each text.
export const createFeatures = page => {
  const { t } = page;
  const folder = art('folder');

  return [
    {
      name: 'Dock', text: t('Pinned and open apps, live previews, and a bin. On any side of the screen.'),
      glimpse: html`<div class="f-dock">${artOfBoth('files-mac', 'files-gnome')}${artOfBoth('apps-mac', 'apps-gnome')}${['browser', 'terminal', 'trash'].map(name => art(name))}</div>`
    },
    {
      name: t('Top bar'), text: t('A menu for the window in use, tray icons, music, clock and quick settings.'),
      glimpse: html`<div class="f-bar">${glyph('windows-mark')}<b>${t('Files')}</b><span>${['volume', 'search', 'sliders'].map(glyph)}<em class="clock"></em></span></div>`
    },
    {
      name: t('Windows', 'feature'), text: t('Buttons on the side you like, snapping, neighbors that resize together, and an overview of everything open.'),
      glimpse: html`<div class="f-split"><div><i></i><i></i><i></i></div><div><i></i><i></i><i></i></div></div>`
    },
    {
      name: t('Files'), text: t('Disks, network and Linux folders in one place, with quick look on the space bar.'),
      glimpse: html`<div class="f-files">${folder}${smallPicture(page, 'dunes')}${smallPicture(page, 'pixel')}${folder}</div>`
    },
    {
      name: t('Terminal'), text: t('PowerShell, Git Bash and WSL in tabs, with suggestions and a warning before dangerous commands.'),
      glimpse: html`<div class="f-term">PS C:\\projects&gt; <i>git</i> st<span class="caret"></span><em>atus</em></div>`
    },
    {
      name: t('Settings'), text: t('Sound, screens, Wi-Fi, Bluetooth, power, storage and accounts, without going back and forth.'),
      glimpse: html`<div class="f-set"><span>${t('Night light')}</span><i></i></div>`
    },
    {
      name: t('Task manager'), text: t('What is using the processor, memory, disk and network, and a way to end it.'),
      glimpse: html`<div class="f-load"><b>${t('Processor')}</b><strong>12%</strong><svg viewBox="0 0 100 40" preserveAspectRatio="none"><path vector-effect="non-scaling-stroke" d="${loadLine}"/></svg></div>`
    },
    {
      name: t('Desktop'), text: t('Icons that stay where you put them, stacks, wallpapers and widgets.'),
      glimpse: html`<div class="f-desk"><span>${folder}${t('College')}</span><span>${smallPicture(page, 'root')}${t('Roots.jpg')}</span></div>`
    },
    {
      name: t('Notifications'), text: t('The notifications of Windows in a panel of its own, with a calendar and Do Not Disturb.'),
      glimpse: html`<div class="f-note">${art('mail')}<div><b>${t('Mail')}</b><span>${t('Your order is on its way')}</span></div></div>`
    }
  ];
};
