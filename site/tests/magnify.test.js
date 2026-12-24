import assert from 'node:assert/strict';
import { test } from 'node:test';
import { getMagnifiedSize, reach } from '../src/components/dock/magnify.client.js';

const sizes = { size: 50, peak: 84 };

test('the icon under the mouse has the biggest size', () => {
  assert.equal(getMagnifiedSize(0, sizes), 84);
});

test('an icon far from the mouse stays as it is', () => {
  assert.equal(getMagnifiedSize(reach, sizes), 50);
  assert.equal(getMagnifiedSize(reach * 3, sizes), 50);
});

test('an icon halfway grows half', () => {
  assert.equal(Math.round(getMagnifiedSize(reach / 2, sizes)), 67);
});
