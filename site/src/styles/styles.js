// The order matters: when two rules are equally strong, the last one wins.
const components = [
  'desktop', 'window', 'file-grid', 'files', 'settings', 'terminal', 'task-manager', 'trash', 'read-me',
  'top-bar', 'popover', 'quick-settings', 'system-menu', 'launcher', 'dock', 'taskbar',
  'features', 'shortcuts', 'theme-editor', 'closing', 'install', 'footer', 'skip-link', 'not-found'
];

export const styles = [
  'styles/base.css',
  ...components.map(name => `components/${name}/${name}.css`),
  'styles/motion.css'
];
