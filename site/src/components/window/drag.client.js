// How much of the window stays inside when it is dragged out.
const visibleWidth = 90;
const visibleHeight = 110;

const clamp = (value, min, max) => Math.min(max, Math.max(min, value));

const follow = (win, stage, grip, start) => {
  const left = win.offsetLeft - start.clientX;
  const top = win.offsetTop - start.clientY;
  const move = event => {
    win.style.left = `${clamp(left + event.clientX, visibleWidth - win.offsetWidth, stage.clientWidth - visibleWidth)}px`;
    win.style.top = `${clamp(top + event.clientY, 0, stage.clientHeight - visibleHeight)}px`;
  };

  win.classList.add('dragging');
  grip.setPointerCapture(start.pointerId);
  grip.addEventListener('pointermove', move);
  grip.addEventListener('lostpointercapture', () => {
    grip.removeEventListener('pointermove', move);
    win.classList.remove('dragging');
  }, { once: true });
};

export const makeDraggable = (win, stage) => {
  for (const grip of win.querySelectorAll('.grip')) {
    grip.addEventListener('pointerdown', event => {
      if (event.target.closest('button, input') || win.classList.contains('full')) return;
      follow(win, stage, grip, event);
    });
  }
};
