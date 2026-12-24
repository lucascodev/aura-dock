import { languages } from './languages/languages.js';
import { siteAddress } from './project.js';

const alternates = languages.map(({ code, folder }) => `    <xhtml:link rel="alternate" hreflang="${code}" href="${siteAddress}${folder}"/>`).join('\n');

const entry = ({ folder }) => `  <url>
    <loc>${siteAddress}${folder}</loc>
${alternates}
  </url>`;

export const sitemap = () => `<?xml version="1.0" encoding="UTF-8"?>
<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">
${languages.map(entry).join('\n')}
</urlset>
`;
