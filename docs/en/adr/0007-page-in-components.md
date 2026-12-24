# 0007. Page of the project in components, built without packages

Date: 2026-12-24. Status: accepted.

## Context

The page works like the app: it has windows, a dock, settings and a terminal, in English and in Portuguese. It was two HTML files of 135 KB with the same structure, one script and one style. Each change had to be made twice, and the two languages were already different in some places.

## Decision

1. What is published is still plain HTML, CSS and JavaScript, with nothing to load from other sites.
2. Each part of the page is a folder, with its HTML, style, texts and behavior.
3. A small builder in Node writes one page for each language from the same source. English is in the components, and Portuguese in a dictionary.
4. The build fails when a translation is missing or left over.
5. The builder and its tests use only what comes with Node.
6. A content policy in the page accepts files only from the site itself, and lets it send nothing. There are no cookies, no visit counter and nothing of other companies.

## Alternatives

- **HTML by hand**: needs no build, but keeps the repetition and the mistakes that come with it.
- **Web components in the browser**: separates the parts, but the content appears only after the script runs, which is worse for search engines and slow connections.
- **Astro or Eleventy**: do this and more, but bring hundreds of packages to update for one page.
- **React or Vue**: made for apps. The page would load more code than it has today.

## Consequences

- Who changes the page needs Node, and runs a command to see the result.
- The builder is ours to keep. If the page becomes a site with many pages, Astro is worth a new look.
- Something from another site, such as a video or a counter, does not work until the policy in `head/content-policy.js` changes. That is on purpose.
- GitHub Pages does not let us send headers. So the page cannot refuse to be shown inside another site. There is little risk, because it has no sign-in and no form.
- A wrong or forgotten translation stops the pull request, not the visitor.
