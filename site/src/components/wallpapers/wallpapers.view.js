import { html } from '../../lib/html.js';
import { firstWallpaper, wallpapers } from './wallpapers.data.js';

export const smallPicture = ({ asset }, id, { isLazy = true } = {}) =>
  html`<img src="${asset(`wallpapers/${id}-small.webp`)}" alt=""${isLazy && html` loading="lazy"`}>`;

// The names are the ones of the files, which are the same in every language.
export const wallpaperButtons = (page, { hasNames }) => wallpapers.map(({ id, collection, name, ground }) => html`
<button type="button" data-wall="${page.asset(`wallpapers/${id}.webp`)}" data-ground="${ground}" aria-pressed="${id === firstWallpaper.id}"${!hasNames && html` aria-label="${name}"`}>${smallPicture(page, id)}${hasNames && html`<span>${collection} - ${name}</span>`}</button>`);
