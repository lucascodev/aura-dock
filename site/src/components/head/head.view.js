import { html } from '../../lib/html.js';
import { languages } from '../../languages/languages.js';
import { siteAddress } from '../../project.js';
import { firstWallpaper } from '../wallpapers/wallpapers.data.js';
import { contentPolicy } from './content-policy.js';
import { structuredData } from './structured-data.js';

const alternate = ({ code, folder }) => html`
  <link rel="alternate" hreflang="${code}" href="${siteAddress}${folder}">`;

const preload = address => html`
  <link rel="modulepreload" href="${address}">`;

// The policy comes before anything that the browser could load.
export const essentials = asset => html`<meta charset="utf-8">
  <meta http-equiv="Content-Security-Policy" content="${contentPolicy}">
  <meta name="referrer" content="strict-origin-when-cross-origin">
  <meta name="viewport" content="width=device-width,initial-scale=1">
  <meta name="theme-color" content="#0b2c2a">
  <link rel="icon" href="${asset('icon.svg')}" type="image/svg+xml">
  <link rel="apple-touch-icon" href="${asset('icon-256.png')}">
  <link rel="stylesheet" href="${asset('style.css')}">`;

export const head = ({ language, t, asset }, scripts) => {
  const title = t('Aura Dock: Windows, your way');
  const description = t('A dock, top bar, file manager, terminal and settings for Windows 11, inspired by macOS, GNOME and KDE. Free and open source.');
  const address = siteAddress + language.folder;
  const picture = `${siteAddress}social-${language.code}.png`;

  return html`<head>
  ${essentials(asset)}
  <title>${title}</title>
  <meta name="description" content="${description}">
  <link rel="canonical" href="${address}">${languages.map(alternate)}
  <link rel="alternate" hreflang="x-default" href="${siteAddress}">
  <meta property="og:type" content="website">
  <meta property="og:site_name" content="Aura Dock">
  <meta property="og:url" content="${address}">
  <meta property="og:title" content="${title}">
  <meta property="og:description" content="${description}">
  <meta property="og:image" content="${picture}">
  <meta property="og:image:width" content="1280">
  <meta property="og:image:height" content="640">
  <meta property="og:image:alt" content="${title}">
  <meta property="og:locale" content="${language.locale}">${languages.filter(item => item !== language).map(({ locale }) => html`
  <meta property="og:locale:alternate" content="${locale}">`)}
  <meta name="twitter:card" content="summary_large_image">
  <link rel="preload" href="${asset(`wallpapers/${firstWallpaper.id}.webp`)}" as="image" fetchpriority="high">
  <link rel="preload" href="${asset('fonts/cantarell-700.woff2')}" as="font" type="font/woff2" crossorigin>${scripts.map(path => preload(asset(path)))}
  ${structuredData({ language, address, description, picture })}
  <script type="module" src="${asset('scripts/main.client.js')}"></script>
</head>`;
};
