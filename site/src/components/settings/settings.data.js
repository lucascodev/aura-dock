// The rows of a page can be: value (only text), toggle, slider and choices.
// "sync" is for a setting that also exists in another place, such as the quick settings.
const value = (name, text) => ({ kind: 'value', name, text });
const toggle = (name, options = {}) => ({ kind: 'toggle', name, ...options });
const slider = (name, start, { min = 0, max = 100, unit = '%', sync } = {}) => ({ kind: 'slider', name, start, min, max, unit, sync });
const choices = (name, options, chosen = options[0]) => ({ kind: 'choices', name, options, chosen });

export const firstPage = 'display';

export const createSettingsPages = t => [
  {
    id: 'general', name: t('General'), icon: 'gear', color: '#8e8e93',
    groups: [{
      name: t('This PC'),
      rows: [
        value(t('System'), 'Windows 11 Pro'),
        value(t('Processor'), t('8 cores, 16 threads')),
        value(t('Memory'), '32 GB'),
        value(t('On for'), '3 h 12 min')
      ]
    }]
  },
  {
    id: 'look', name: t('Appearance'), icon: 'brush', color: '#bf5af2',
    groups: [{
      rows: [
        toggle(t('Apps in dark mode'), { isOn: true, sync: 'dark' }),
        toggle(t('Windows in dark mode'), { isOn: true, note: t('Menus and panels of Windows itself.') }),
        toggle(t('Transparency'), { isOn: true, sync: 'clear' })
      ]
    }]
  },
  { id: 'walls', name: t('Wallpaper'), icon: 'picture', color: '#ff375f', hasWallpapers: true },
  {
    id: 'display', name: t('Display'), icon: 'screen', color: '#0a84ff',
    groups: [
      {
        rows: [
          slider(t('Brightness'), 80, { sync: 'bright' }),
          choices(t('Resolution'), ['3440 × 1440', '2560 × 1440', '1920 × 1080']),
          choices(t('Refresh rate'), ['144 Hz', '100 Hz', '60 Hz'])
        ]
      },
      {
        name: t('Night light'),
        rows: [toggle(t('Night light'), { sync: 'night' }), slider(t('Strength'), 45, { min: 5, sync: 'warm' })]
      }
    ]
  },
  {
    id: 'sound', name: t('Sound'), icon: 'volume', color: '#ff375f',
    groups: [
      {
        rows: [
          slider('Volume', 62, { sync: 'volume' }),
          toggle(t('Mute'), { sync: 'mute' }),
          choices(t('Output'), [t('Headphones'), t('Speakers'), 'Monitor']),
          choices(t('Microphone'), ['Headset', 'Webcam']),
          slider(t('Microphone volume'), 74)
        ]
      },
      { name: t('Volume of each app'), rows: [slider(t('Browser'), 100), slider(t('Music'), 55)] }
    ]
  },
  {
    id: 'net', name: t('Network and Bluetooth'), icon: 'globe', color: '#30b0c7',
    groups: [
      { rows: [toggle('Bluetooth', { isOn: true, sync: 'bt' })] },
      {
        name: t('Current connection'),
        rows: [
          value(t('Adapter'), 'Ethernet'),
          value(t('IP address'), '192.168.0.12'),
          value(t('Router'), '192.168.0.1'),
          value(t('Link speed'), '1 Gbps')
        ]
      }
    ]
  },
  {
    id: 'notify', name: t('Notifications'), icon: 'bell', color: '#ff453a',
    groups: [
      { rows: [toggle(t('Do not disturb'), { sync: 'quiet' })] },
      {
        name: t('Notifications of each app'),
        rows: [toggle(t('Mail'), { isOn: true }), toggle(t('Browser'), { isOn: true }), toggle(t('Music'))]
      }
    ]
  },
  {
    id: 'mouse', name: t('Mouse and keyboard'), icon: 'pointer', color: '#636366',
    groups: [{
      name: 'Mouse',
      rows: [
        slider(t('Pointer speed'), 10, { min: 1, max: 20, unit: '' }),
        toggle(t('Pointer acceleration'), { isOn: true }),
        slider(t('Lines per wheel notch'), 3, { min: 1, max: 20, unit: '' }),
        toggle(t('Swap left and right buttons'))
      ]
    }]
  },
  {
    id: 'power', name: t('Power'), icon: 'bolt', color: '#ff9f0a',
    groups: [{
      rows: [
        choices(t('Turn the screen off after'), ['5 min', '10 min', '30 min', t('Never')], '10 min'),
        choices(t('Suspend the PC after'), ['30 min', '1 h', t('Never')], t('Never')),
        choices(t('Power mode'), [t('Saving'), t('Balanced'), t('Performance')], t('Balanced'))
      ]
    }]
  },
  {
    id: 'start', name: t('Startup'), icon: 'power', color: '#30d158',
    groups: [
      { rows: [toggle(t('Open Aura Dock with Windows'), { isOn: true })] },
      {
        name: t('Apps that open with Windows'),
        rows: [toggle(t('Mail'), { isOn: true }), toggle(t('Music')), toggle(t('Code editor'))]
      }
    ]
  }
];
