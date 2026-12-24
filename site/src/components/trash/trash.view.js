import { html } from '../../lib/html.js';
import { fileArt, folderArt } from '../../lib/icons.js';
import { fileGrid } from '../file-grid/file-grid.view.js';
import { smallPicture } from '../wallpapers/wallpapers.view.js';
import { appWindow, windowHead } from '../window/window.view.js';

export const trash = page => {
  const { t, decimal } = page;
  const items = [
    { name: t('Old project'), detail: t('Folder'), picture: folderArt() },
    { name: t('Draft.docx'), detail: '48 KB', picture: fileArt('DOC') },
    { name: t('Blurry.jpg'), detail: `${decimal(1.9)} MB`, picture: smallPicture(page, 'breeze') },
    { name: 'setup.zip', detail: '22 MB', picture: fileArt('ZIP') }
  ];

  return appWindow(page, { app: 'trash', name: t('Trash'), canMaximize: false }, html`
  ${windowHead(t('Trash'))}
  ${fileGrid(items)}
  <div class="end"><span data-bin data-empty="${t('The trash is empty')}">${items.length} ${t('items')}</span><button type="button" class="pill on" data-clear>${t('Empty the trash…')}</button></div>`);
};
