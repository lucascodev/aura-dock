import { setUpClosing } from './components/closing/closing.client.js';
import { createDesktop } from './components/desktop/desktop.client.js';
import { setUpCopy } from './components/install/copy.client.js';
import { setUpShortcuts } from './components/shortcuts/shortcuts.client.js';
import { setUpThemeEditor } from './components/theme-editor/theme-editor.client.js';
import { setUpClocks } from './components/top-bar/clock.client.js';
import { setUpWallpapers } from './components/wallpapers/wallpapers.client.js';

const root = document.documentElement;
const find = selector => document.querySelector(selector);

const desk = find('.desk');
const desktop = createDesktop(desk, root);

setUpWallpapers(root);
setUpClocks(root);
setUpShortcuts({ section: find('.keys'), desk, ...desktop });
setUpThemeEditor(find('.sample'));
setUpClosing(find('.leave'), desktop);
setUpCopy(find('.shellbox'));
