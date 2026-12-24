// Less than this and the person is already seeing the desktop.
const farEnough = 200;

// Goes up to the desktop, and leaves a button to come back.
export const createDesktopVisit = back => {
  let origin = 0;

  back.addEventListener('click', () => {
    back.hidden = true;
    scrollTo({ top: origin });
  });

  return () => {
    origin = scrollY;
    back.hidden = origin < farEnough;
    scrollTo({ top: 0 });
  };
};
