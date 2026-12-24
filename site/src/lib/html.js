// Text that is already HTML. Anything else is escaped before it goes to the page.
class Html {
  constructor(text) { this.text = text; }
  toString() { return this.text; }
}

const escapes = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' };
const escape = text => String(text).replace(/[&<>"]/g, character => escapes[character]);

const render = value => {
  if (value === null || value === undefined || value === false) return '';
  if (Array.isArray(value)) return value.map(render).join('');
  return value instanceof Html ? value.text : escape(value);
};

export const raw = text => new Html(text);

export const html = (strings, ...values) => raw(String.raw({ raw: strings }, ...values.map(render)));

// An attribute without a value, such as hidden or disabled.
export const flag = (name, isOn) => isOn && raw(` ${name}`);
