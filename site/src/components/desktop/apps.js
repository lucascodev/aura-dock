import { art, artOfBoth } from '../../lib/icons.js';

// The apps that appear in the dock, in the apps screen and in the task manager.
export const createApps = t => ({
  apps: { name: t('Apps'), icon: artOfBoth('apps-mac', 'apps-gnome') },
  browser: { name: t('Browser'), icon: art('browser'), category: 'internet' },
  calculator: { name: t('Calculator'), icon: art('calculator'), category: 'system' },
  code: { name: t('Code editor'), icon: art('code'), category: 'development' },
  files: { name: t('Files'), icon: artOfBoth('files-mac', 'files-gnome'), category: 'system' },
  look: { name: t('Aura Dock settings'), icon: art('look'), category: 'system' },
  mail: { name: t('Mail'), icon: art('mail'), category: 'internet' },
  music: { name: t('Music'), icon: art('music'), category: 'creation' },
  notes: { name: t('Notes'), icon: art('notes'), category: 'office' },
  photos: { name: t('Photos'), icon: art('photos'), category: 'creation' },
  settings: { name: t('Settings'), icon: art('settings'), category: 'system' },
  tasks: { name: t('Task Manager'), icon: art('tasks'), category: 'system' },
  terminal: { name: t('Terminal'), icon: art('terminal'), category: 'development' },
  trash: { name: t('Trash'), icon: art('trash'), category: 'system' },
  wallpapers: { name: t('Wallpapers'), icon: art('wallpapers'), category: 'system' }
});
