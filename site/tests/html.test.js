import assert from 'node:assert/strict';
import { test } from 'node:test';
import { flag, html, raw } from '../src/lib/html.js';

test('text is escaped, and what is already HTML is not', () => {
  assert.equal(html`<p title="${'"a"'}">${'<b>'}${html`<i>${'&'}</i>`}${raw('<hr>')}</p>`.toString(), '<p title="&quot;a&quot;">&lt;b&gt;<i>&amp;</i><hr></p>');
});

test('lists are joined, and nothing is written for what does not exist', () => {
  assert.equal(html`${[1, 2]}${null}${undefined}${false}${0}`.toString(), '120');
});

test('a flag appears only when it is on', () => {
  assert.equal(html`<p${flag('hidden', true)}><p${flag('hidden', false)}>`.toString(), '<p hidden><p>');
});
