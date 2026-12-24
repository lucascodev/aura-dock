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

// With its own colors. The style is for the ones that change from macOS to GNOME.
export const art = (name, style) => raw(load(`art/${name}`).replace('class="art"', style ? `class="art only-${style}"` : 'class="art"'));

export const artOfBoth = (mac, gnome) => [art(mac, 'mac'), art(gnome, 'gnome')];

export const folderArt = () => artOfBoth('folder', 'folder-gnome');

export const fileArt = label => raw(load('art/file').replace('LABEL', html`${label}`));
