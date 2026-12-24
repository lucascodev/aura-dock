import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import { readFile, readdir } from 'node:fs/promises';
import { dirname, join, sep } from 'node:path';
import { before, test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { buildSite, output } from '../build/site.js';
import { languages } from '../src/languages/languages.js';
import { siteAddress } from '../src/project.js';
import { styles } from '../src/styles/styles.js';

const source = fileURLToPath(new URL('../src', import.meta.url));
const isLocal = address => !/^(https?:|data:|#)/.test(address);
const findAll = (text, pattern) => [...text.matchAll(pattern)].map(match => match[1]);
const readPage = ({ folder }) => readFile(join(output, folder, 'index.html'), 'utf8');

// The build itself fails when a translation is missing or left over.
before(buildSite);

for (const language of languages) {
  test(`${language.code}: every local file that the page asks for exists`, async () => {
    const page = await readPage(language);
    const addresses = findAll(page, / (?:src|href|data-wall)="([^"]+)"/g).filter(isLocal);
    const missing = addresses.filter(address => !existsSync(join(output, language.folder, address)));
    assert.ok(addresses.length > 0);
    assert.deepEqual(missing, []);
  });

  test(`${language.code}: ids are unique, and labels and links find them`, async () => {
    const page = await readPage(language);
    const ids = findAll(page, / id="([^"]+)"/g);
    const wanted = [...findAll(page, / for="([^"]+)"/g), ...findAll(page, / (?:href|data-to)="#([^"]+)"/g), ...findAll(page, /url\(#([^)]+)\)/g)];
    assert.deepEqual(ids.filter((id, index) => ids.indexOf(id) !== index), []);
    assert.deepEqual(wanted.filter(id => !ids.includes(id)), []);
  });
}

test('404: the paths start at the root of the site, and exist', async () => {
  const root = new URL(siteAddress).pathname;
  const page = await readFile(join(output, '404.html'), 'utf8');
  const addresses = findAll(page, / (?:src|href)="([^"]+)"/g);
  assert.deepEqual(addresses.filter(address => !address.startsWith(root) || !existsSync(join(output, address.slice(root.length)))), []);
});

for (const path of [...languages.map(({ folder }) => `${folder}index.html`), '404.html']) {
  test(`${path}: nothing runs or loads from outside the site`, async () => {
    const page = await readFile(join(output, path), 'utf8');
    const scripts = findAll(page, /<script([^>]*)>/gi).filter(attributes => !attributes.includes('application/ld+json'));
    const loaded = [
      ...findAll(page, / src="([^"]+)"/gi),
      ...findAll(page, /<link rel="(?:stylesheet|icon|apple-touch-icon|preload|modulepreload)" href="([^"]+)"/gi)
    ];
    assert.ok(page.indexOf('Content-Security-Policy') < page.search(/<(?:link|script)/i));
    assert.deepEqual(scripts.filter(attributes => !attributes.includes(' src=')), []);
    assert.deepEqual(loaded.filter(address => /^(?:[a-z]+:|\/\/)/i.test(address)), []);
    assert.doesNotMatch(page, / on[a-z]+="| (?:src|href)="javascript:|<style|<iframe/i);
  });
}

test('every style of the source goes to the page', async () => {
  const files = (await readdir(source, { recursive: true })).filter(path => path.endsWith('.css')).map(path => path.split(sep).join('/'));
  assert.deepEqual([...styles].sort(), files.sort());
});

test('the files that the styles ask for exist', async () => {
  const text = await readFile(join(output, 'style.css'), 'utf8');
  assert.deepEqual(findAll(text, /url\(([^)]+)\)/g).filter(isLocal).filter(path => !existsSync(join(output, path))), []);
});

test('the browser modules find each other', async () => {
  const scripts = join(output, 'scripts');
  const files = (await readdir(scripts, { recursive: true })).filter(path => path.endsWith('.js'));
  const imports = await Promise.all(files.map(async path => {
    const text = await readFile(join(scripts, path), 'utf8');
    return findAll(text, /from '([^']+)'/g).map(address => join(scripts, dirname(path), address));
  }));
  assert.deepEqual(imports.flat().filter(path => !existsSync(path)), []);
});
