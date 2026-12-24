import { raw } from '../../lib/html.js';
import { links, repository } from '../../project.js';

// Tells search engines what the program is. The "<" is written in another way so that no text can close the tag.
export const structuredData = ({ language, address, description, picture }) => {
  const data = {
    '@context': 'https://schema.org',
    '@type': 'SoftwareApplication',
    name: 'Aura Dock',
    description,
    url: address,
    image: picture,
    inLanguage: language.code,
    applicationCategory: 'UtilitiesApplication',
    operatingSystem: 'Windows 11',
    downloadUrl: links.latestRelease,
    license: links.license,
    isAccessibleForFree: true,
    offers: { '@type': 'Offer', price: '0', priceCurrency: 'USD' },
    sameAs: repository
  };
  return raw(`<script type="application/ld+json">${JSON.stringify(data).replaceAll('<', '\\u003c')}</script>`);
};
