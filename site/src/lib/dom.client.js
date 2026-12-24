export const all = (selector, parent = document) => [...parent.querySelectorAll(selector)];

// For searches: "Código" and "codigo" are the same.
export const plain = text => text.normalize('NFD').replace(/[\u0300-\u036f]/g, '').trim().toLowerCase();

export const pressOnly = (buttons, chosen) => {
  for (const button of buttons) button.setAttribute('aria-pressed', button === chosen);
};

export const markCurrent = (items, current) => {
  for (const item of items) {
    if (item === current) item.setAttribute('aria-current', 'true');
    else item.removeAttribute('aria-current');
  }
};
