import { cp, mkdir, readFile, readdir, rm, writeFile } from 'node:fs/promises';
import { dirname, join, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { notFound } from '../src/components/not-found/not-found.view.js';
import { languages } from '../src/languages/languages.js';
import { page } from '../src/page.js';
import { createPageContext } from '../src/page-context.js';
import { sitemap } from '../src/sitemap.js';
import { styles } from '../src/styles/styles.js';

const folder = fileURLToPath(new URL('..', import.meta.url));
const source = join(folder, 'src');

export const output = join(folder, 'dist');

const write = async (path, text) => {
  await mkdir(dirname(path), { recursive: true });
  await writeFile(path, text);
};

const joinStyles = async () => {
  const texts = await Promise.all(styles.map(path => readFile(join(source, path), 'utf8')));
  return texts.join('\n');
};

// The browser modules go with the same folders of the source, so the imports between them still work.
const findScripts = async () => {
  const files = await readdir(source, { recursive: true });
  return files.filter(path => path.endsWith('.client.js')).map(path => path.split(sep).join('/')).sort();
};

// Only after every page is written it is possible to know which translations were not used.
const checkTranslations = contexts => {
  const problems = contexts.flatMap(({ language, getProblems }) => getProblems().map(problem => `${language.code}, ${problem}`));
  if (problems.length > 0) throw new Error(`Translations:\n  ${problems.join('\n  ')}`);
};

const createPages = scripts => {
  const contexts = languages.map(createPageContext);
  const addresses = scripts.map(path => `scripts/${path}`);
  const pages = contexts.map(context => ({ path: `${context.language.folder}index.html`, text: page(context, addresses) }));
  pages.push({ path: '404.html', text: notFound(contexts) });
  checkTranslations(contexts);
  return pages;
};

export const buildSite = async () => {
  const scripts = await findScripts();
  const pages = createPages(scripts);

  await rm(output, { recursive: true, force: true });
  await cp(join(folder, 'public'), output, { recursive: true });
  await Promise.all([
    write(join(output, 'style.css'), await joinStyles()),
    ...scripts.map(path => cp(join(source, path), join(output, 'scripts', path))),
    write(join(output, 'sitemap.xml'), sitemap()),
    ...pages.map(({ path, text }) => write(join(output, path), text))
  ]);
};
