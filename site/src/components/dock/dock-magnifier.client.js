import { all } from '../../lib/dom.client.js';
import { getMagnifiedSize } from './magnify.client.js';

const prefersCalm = matchMedia('(prefers-reduced-motion: reduce)');

// "getSizes" gives the size at rest and the biggest one, or nothing when this dock does not grow.
export const createDockMagnifier = (dock, getSizes) => {
  const icons = all('button', dock);
  let centers = [];

  const settle = () => { for (const icon of icons) icon.removeAttribute('style'); };

  // The distances are from where the icons are at rest, so the dock does not shake.
  const measure = () => {
    settle();
    centers = icons.map(icon => {
      const { left, width } = icon.getBoundingClientRect();
      return left + width / 2;
    });
  };

  const swell = x => {
    const sizes = getSizes();
    if (!sizes) return;
    icons.forEach((icon, index) => {
      icon.style.width = icon.style.height = `${getMagnifiedSize(Math.abs(x - centers[index]), sizes)}px`;
    });
  };

  // Shows the size without a mouse over the dock. Hidden icons have no center.
  const preview = () => {
    measure();
    swell(centers[Math.floor(centers.filter(Boolean).length / 2)]);
  };

  dock.addEventListener('pointerenter', measure);
  dock.addEventListener('pointerleave', settle);
  dock.addEventListener('pointercancel', settle);
  dock.addEventListener('pointermove', event => { if (!prefersCalm.matches) swell(event.clientX); });

  return { settle, preview };
};
