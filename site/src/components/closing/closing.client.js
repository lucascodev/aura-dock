export const setUpClosing = (section, { windows, styles, visitDesktop }) => {
  section.querySelector('[data-turn-off]').addEventListener('click', () => {
    styles.set('off');
    windows.show('readme');
    visitDesktop();
  });
};
