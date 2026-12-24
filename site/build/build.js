import { buildSite, output } from './site.js';

await buildSite();
console.log(`The site is in ${output}`);
