const plain = (label, width = 1) => ({ label, width });
const held = (label, width) => ({ label, width, isHeld: true });
const lit = (label, name, app, width = 1) => ({ label, name, app, width });

const plainKeys = labels => [...labels].map(label => plain(label));

// The keys with a name are the ones that Aura Dock uses. The ones with an app open it in the demo.
export const createKeyboard = t => [
  [lit('Esc', t('Tasks'), 'tasks'), ...plainKeys('1234567890-='), plain('⌫', 2)],
  [
    plain('Tab', 1.5), ...plainKeys('QW'), lit('E', t('Files'), 'files'), ...plainKeys('RTYU'),
    lit('I', t('Settings', 'key'), 'settings'), ...plainKeys('OP[]'), plain('\\', 1.5)
  ],
  [
    plain('Caps', 1.75), lit('A', t('Quick'), 'quick'), lit('S', t('Search', 'key'), 'apps'), ...plainKeys('DFGHJKL;\''), plain('Enter', 2.25)
  ],
  [held('Shift', 2.25), ...plainKeys('ZXCVB'), lit('N', t('Calendar')), ...plainKeys('M,./'), plain('Shift', 2.75)],
  [
    held('Ctrl', 1.25), lit('Win', t('Apps'), 'apps', 1.25), plain('Alt', 1.25), plain('', 6.25),
    plain('Alt', 1.25), plain('Fn', 1.25), plain('Menu', 1.25), plain('Ctrl', 1.25)
  ]
];

export const createShortcuts = t => [
  { keys: 'Win', name: t('All apps, with search'), app: 'apps' },
  { keys: 'Win + E', name: t('Files'), app: 'files' },
  { keys: 'Win + I', name: t('Settings'), app: 'settings' },
  { keys: 'Win + A', name: t('Quick settings'), app: 'quick' },
  { keys: 'Ctrl + Shift + Esc', name: t('Task manager'), app: 'tasks' }
];
