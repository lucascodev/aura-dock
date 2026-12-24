const answerTime = 2000;

export const setUpCopy = box => {
  const button = box.querySelector('[data-copy]');
  const commands = box.querySelector('pre');
  const label = button.textContent;

  button.addEventListener('click', async () => {
    try {
      await navigator.clipboard.writeText(commands.textContent);
      button.textContent = button.dataset.copy;
      setTimeout(() => { button.textContent = label; }, answerTime);
    } catch {
      // The browser can refuse the clipboard. The text stays selected, ready to be copied by hand.
      getSelection().selectAllChildren(commands);
    }
  });
};
