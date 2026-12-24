import { readFileSync } from 'node:fs';
import { html, raw } from './html.js';

const read = path => readFileSync(new URL(`../icons/${path}.svg`, import.meta.url), 'utf8').trim();

const cache = new Map();
const load = path => {
  if (!cache.has(path)) cache.set(path, read(path));
  return cache.get(path);
};

// The colors that the drawings share. Goes once in the page, before any drawing.
export const gradients = () => raw(load('gradients'));

// One color, the same of the text around it.
export const glyph = name => raw(load(`glyphs/${name}`));

// With its own colors. The styles are for the ones that change with the system.
export const art = (name, ...styles) => raw(load(`art/${name}`).replace('class="art"', `class="${['art', ...styles.map(style => `only-${style}`)].join(' ')}"`));

export const appsArt = () => [art('apps-mac', 'mac'), art('apps-gnome', 'gnome'), art('apps-kde', 'kde')];

export const filesArt = () => [art('files-mac', 'mac'), art('files-gnome', 'gnome'), art('folder', 'kde')];

export const folderArt = () => [art('folder', 'mac', 'kde'), art('folder-gnome', 'gnome')];

export const fileArt = label => raw(load('art/file').replace('LABEL', html`${label}`));
