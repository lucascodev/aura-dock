import { html } from '../../lib/html.js';
import { glyph } from '../../lib/icons.js';

const toggle = ({ setting, icon, name, on, off, isOn = false }) => html`
    <button type="button" class="toggle" data-sync="${setting}" data-yes="${on}" data-no="${off}" aria-pressed="${isOn}"><span>${glyph(icon)}</span><span><b>${name}</b><small>${isOn ? on : off}</small></span></button>`;

const level = ({ setting, icon, name, value }) => html`
  <label class="level"><b>${name}</b><span>${glyph(icon)}<input type="range" value="${value}" data-sync="${setting}"></span></label>`;

const shortcut = ({ page, icon, name }) => html`
    <button type="button" class="short" data-open-page="${page}" aria-label="${name}" title="${name}">${glyph(icon)}</button>`;

export const quickSettings = ({ t }) => {
  const state = { on: t('On'), off: t('Off') };
  const toggles = [
    { setting: 'net', icon: 'plug', name: t('Network'), on: 'Ethernet', off: t('Disconnected'), isOn: true },
    { setting: 'bt', icon: 'bluetooth', name: 'Bluetooth', ...state, isOn: true },
    { setting: 'dark', icon: 'contrast', name: t('Dark mode'), ...state, isOn: true },
    { setting: 'quiet', icon: 'moon', name: t('Do not disturb'), ...state },
    { setting: 'night', icon: 'sun', name: t('Night light'), on: t('On', 'light'), off: t('Off', 'light') },
    { setting: 'mute', icon: 'volume', name: t('Mute'), ...state }
  ];
  const levels = [
    { setting: 'bright', icon: 'sun', name: t('Monitor brightness'), value: 80 },
    { setting: 'volume', icon: 'volume', name: t('Sound'), value: 62 }
  ];
  const shortcuts = [
    { page: 'display', icon: 'screen', name: t('Display') },
    { page: 'sound', icon: 'volume', name: t('Sound') },
    { page: 'power', icon: 'bolt', name: t('Power') },
    { page: 'general', icon: 'gear', name: t('Settings') }
  ];

  return html`
<div class="pop quick" data-panel-of="quick" hidden>
  <div class="toggles">${toggles.map(toggle)}
  </div>${levels.map(level)}
  <div class="shorts">${shortcuts.map(shortcut)}
  </div>
</div>`;
};
