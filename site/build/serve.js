import { spawnSync } from 'node:child_process';
import { watch } from 'node:fs';
import { readFile } from 'node:fs/promises';
import { createServer } from 'node:http';
import { extname, join, normalize } from 'node:path';
import { fileURLToPath } from 'node:url';

const port = Number(process.env.PORT ?? 4173);
const folder = fileURLToPath(new URL('..', import.meta.url));
const output = join(folder, 'dist');
const quietTime = 120;

const types = {
  '.html': 'text/html; charset=utf-8', '.css': 'text/css; charset=utf-8', '.js': 'text/javascript; charset=utf-8',
  '.svg': 'image/svg+xml', '.png': 'image/png', '.webp': 'image/webp', '.woff2': 'font/woff2', '.txt': 'text/plain; charset=utf-8'
};

// Another process, because Node keeps the modules that it already read.
const build = () => spawnSync(process.execPath, [join(folder, 'build/build.js')], { stdio: 'inherit' });

build();

let timer;
for (const name of ['src', 'public']) watch(join(folder, name), { recursive: true }, () => {
  clearTimeout(timer);
  timer = setTimeout(build, quietTime);
});

const getFile = address => {
  const path = normalize(decodeURIComponent(new URL(address, 'http://localhost').pathname));
  return join(output, path.endsWith('/') || path.endsWith('\\') ? join(path, 'index.html') : path);
};

createServer(async (request, response) => {
  const file = getFile(request.url);
  try {
    const content = await readFile(file);
    response.writeHead(200, { 'content-type': types[extname(file)] ?? 'application/octet-stream', 'cache-control': 'no-store' });
    response.end(content);
  } catch {
    response.writeHead(404).end('Not found');
  }
}).listen(port, '127.0.0.1', () => console.log(`Open http://localhost:${port}`));
