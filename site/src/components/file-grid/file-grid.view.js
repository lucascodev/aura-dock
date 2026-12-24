import { flag, html } from '../../lib/html.js';

export const fileItem = ({ name, detail, picture, opens }) => html`
<button type="button" class="it"${opens && html` data-go="${opens}"`}><i>${picture}</i><b>${name}</b><small>${detail}</small></button>`;

export const fileGrid = (items, place) => html`
<div class="grid"${place && html` data-place="${place.id}" data-title="${place.name}" data-trail="${place.trail}"`}${flag('hidden', place?.isHidden)}>${items.map(fileItem)}
</div>`;
