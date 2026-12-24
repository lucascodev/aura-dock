import { html } from '../../lib/html.js';
import { siteAddress } from '../../project.js';
import { essentials } from '../head/head.view.js';

const { pathname } = new URL(siteAddress);

const message = ({ language, t }) => html`
  <section lang="${language.code}">
    <h1>${t('This page does not exist')}</h1>
    <p><a href="${pathname}${language.folder}">${t('Go to the page of Aura Dock')}</a></p>
  </section>`;

// GitHub shows the same page for any wrong address, so it has both languages and its paths start at the root.
export const notFound = contexts => html`<!doctype html>
<html lang="${contexts[0].language.code}">
<head>
  ${essentials(path => pathname + path)}
  <meta name="robots" content="noindex">
  <title>404 - Aura Dock</title>
</head>
<body>
<main class="lost">${contexts.map(message)}
</main>
</body>
</html>
`.toString();
