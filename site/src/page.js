import { closing } from './components/closing/closing.view.js';
import { desktop } from './components/desktop/desktop.view.js';
import { features } from './components/features/features.view.js';
import { footer } from './components/footer/footer.view.js';
import { head } from './components/head/head.view.js';
import { install } from './components/install/install.view.js';
import { shortcuts } from './components/shortcuts/shortcuts.view.js';
import { skipLink } from './components/skip-link/skip-link.view.js';
import { themeEditor } from './components/theme-editor/theme-editor.view.js';
import { html } from './lib/html.js';

// The order of the sections in the page. The scripts are the paths that the browser can load early.
export const page = (context, scripts) => html`<!doctype html>
<html lang="${context.language.code}" data-style="mac">
${head(context, scripts)}
<body>
${skipLink(context)}
<main id="top">
${desktop(context)}
${features(context)}
${shortcuts(context)}
${themeEditor(context)}
${closing(context)}
${install(context)}
</main>
${footer(context)}
</body>
</html>
`.toString();
