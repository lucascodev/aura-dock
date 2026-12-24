import { flag, html } from '../../lib/html.js';
import { glyph } from '../../lib/icons.js';
import { appWindow } from '../window/window.view.js';

const powerShell = t => {
  const prompt = 'PS C:\\projects\\aura-dock>';
  return {
    id: 'ps', name: 'PowerShell', place: 'aura-dock', folder: 'C:\\projects\\aura-dock', git: t('⎇ main  •  2 changes'),
    badge: { text: '>_', background: '#5391fe', color: '#fff' },
    lines: [
      html`${prompt} <i class="y">git</i> status --short`,
      html` <i class="r">M</i> README.md`,
      html`<i class="r">??</i> notes.md`,
      html`${prompt} <i class="y">.\\build.ps1</i>`,
      html`<i class="g">${t('Aura Dock is open.')}</i>`,
      html`${prompt} <i class="y">git</i> st<span class="caret"></span><i class="ghost">atus --short</i>`
    ]
  };
};

const ubuntu = t => {
  const prompt = html`<i class="g">${t('you@pc')}</i>:<i class="b">~</i>$`;
  return {
    id: 'ub', name: 'Ubuntu', place: '~', folder: '~', git: '',
    badge: { text: 'U', background: '#f5c55b', color: '#2a2105' },
    lines: [
      html`${prompt} ls`,
      html`<i class="b">projects</i>  <i class="b">backup</i>  todo.txt`,
      html`${prompt} uname -o`,
      'GNU/Linux',
      html`${prompt} <span class="caret"></span>`
    ]
  };
};

const tab = ({ id, name, place, badge }, isFirst) => html`
    <button type="button" class="tab" data-tab="${id}" aria-pressed="${isFirst}"><span class="shell" style="background:${badge.background};color:${badge.color}">${badge.text}</span><b>${name}</b><small>${place}</small></button>`;

const screen = ({ id, folder, git, lines }, isFirst) => html`
  <div class="screen" data-screen="${id}" data-folder="${folder}" data-git="${git}"${flag('hidden', !isFirst)}>${lines.map(line => html`
    <p>${line}</p>`)}
  </div>`;

export const terminal = page => {
  const { t } = page;
  const shells = [powerShell(t), ubuntu(t)];
  const [first] = shells;

  return appWindow(page, { app: 'terminal', name: t('Terminal') }, html`
  <div class="grip tabs">${shells.map(shell => tab(shell, shell === first))}
    <span class="deco">${glyph('plus')}${glyph('chevron-down')}</span>
  </div>${shells.map(shell => screen(shell, shell === first))}
  <div class="status">${glyph('folder')}<span data-folder>${first.folder}</span><span data-git>${first.git}</span></div>`);
};
