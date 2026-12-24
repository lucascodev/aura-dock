// What the browser accepts in the page. Everything comes from the site itself, and nothing is sent anywhere.
// GitHub Pages does not let us send headers, so the policy goes in the page.
const policy = {
  'default-src': "'none'",
  'script-src': "'self'",
  'style-src': "'self'",
  // Some colors and sizes come from the data of the components, in the "style" of the element.
  'style-src-attr': "'unsafe-inline'",
  'img-src': "'self'",
  'font-src': "'self'",
  'base-uri': "'none'",
  'form-action': "'none'",
  // The browser refuses to turn text into HTML or code.
  'require-trusted-types-for': "'script'",
  'trusted-types': "'none'"
};

export const contentPolicy = Object.entries(policy).map(([name, value]) => `${name} ${value}`).join('; ');
