import assert from 'node:assert/strict';
import { test } from 'node:test';
import { createTranslator } from '../src/lib/translator.js';

test('the context chooses between two translations of the same word', () => {
  const { translate } = createTranslator({ On: 'Ligado', 'light|On': 'Ligada' });
  assert.equal(translate('On'), 'Ligado');
  assert.equal(translate('On', 'light'), 'Ligada');
});

test('missing and leftover texts are informed', () => {
  const { translate, getProblems } = createTranslator({ Close: 'Fechar' });
  translate('Open');
  assert.deepEqual(getProblems(), ['missing: Open', 'not used: Close']);
});

test('without a dictionary the text stays in English', () => {
  const { translate, getProblems } = createTranslator(null);
  assert.equal(translate('Open'), 'Open');
  assert.deepEqual(getProblems(), []);
});
