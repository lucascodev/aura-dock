import { html } from '../../lib/html.js';
import { links, repository } from '../../project.js';

const buildCommands = html`git clone ${repository}.git
cd aura-dock
powershell -ExecutionPolicy Bypass -File .\\build.ps1 <span>-CreateShortcut</span>`;

export const install = ({ t, linkIn }) => html`
<section class="install" id="install">
  <div class="steps">
    <h2>${t('Install it')}</h2>
    <p>${t('Download the installer and open it. It installs only for your account, without administrator, and has everything it needs inside.')}</p>
    <a class="get" href="${links.latestRelease}">${t('Download for Windows')}</a>
    <ul>
      <li>${t('It needs Windows 11, 64-bit.')}</li>
      <li>${t('The installer is not signed yet, so Windows may warn you. Choose More info, then Run anyway.')}</li>
      <li>${t('The interface is in Brazilian Portuguese for now. This page shows it in English.')}</li>
      <li>${t('The dock and the bar appear on the main screen only.')}</li>
      <li>${linkIn(t('It is a first version. If something goes wrong, [tell us].'), links.issues)}</li>
    </ul>
  </div>
  <div class="source">
    <h3>${t('Or build it from the code')}</h3>
    <p>${linkIn(t('With the [.NET 10 SDK], free from Microsoft, run these lines in PowerShell. They create a shortcut and open the dock.'), links.sdk)}</p>
    <div class="shellbox">
      <div class="shelltop"><i></i><i></i><i></i><span>PowerShell</span><button type="button" aria-live="polite" data-copy="${t('Copied')}">${t('Copy')}</button></div>
      <pre>${buildCommands}</pre>
    </div>
  </div>
</section>`;
