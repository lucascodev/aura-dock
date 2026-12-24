import { html } from '../../lib/html.js';
import { createFeatures } from './features.data.js';

export const features = page => {
  const items = createFeatures(page);

  return html`
<section class="index" id="what" tabindex="-1">
  <div class="names">
    <h2>${page.t('What comes with it')}</h2>${items.map(({ name, text }) => html`
    <article>
      <h3>${name}</h3>
      <p>${text}</p>
    </article>`)}
  </div>
  <div class="glimpses" aria-hidden="true">${items.map(({ glimpse }) => html`
    <div>${glimpse}</div>`)}
  </div>
</section>`;
};
