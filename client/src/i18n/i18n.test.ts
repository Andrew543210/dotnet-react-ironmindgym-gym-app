import { describe, expect, it } from 'vitest';
import { translate } from '../test/harness';
import { en } from './en';
import type { MessageKey } from './i18n';
import { currentLanguage, setLanguage } from './language';
import { uk } from './uk';

const keys = Object.keys(en) as MessageKey[];

function parameters(message: string | object): Set<string> {
  const forms = typeof message === 'string' ? [message] : Object.values(message as Record<string, string>);
  return new Set(forms.flatMap((form) => [...form.matchAll(/\{(\w+)\}/g)].flatMap((match) => (match[1] ? [match[1]] : []))));
}

describe('dictionaries', () => {
  it('have the same texts in both languages', () => {
    expect(new Set(Object.keys(uk))).toEqual(new Set(keys));
  });

  it('fill every text and every Ukrainian plural form', () => {
    for (const key of keys) {
      const message = uk[key];
      const forms = typeof message === 'string' ? [message] : [message.one, message.few, message.many, message.other];
      for (const form of forms) expect(form.trim(), key).not.toBe('');
    }
  });

  it('use the same parameters in both languages', () => {
    for (const key of keys) expect(parameters(uk[key]), key).toEqual(parameters(en[key]));
  });

  it('write Ukrainian with the typographic apostrophe', () => {
    for (const key of keys) expect(JSON.stringify(uk[key]), key).not.toMatch(/[а-яіїєґ]'[а-яіїєґ]/i);
  });
});

describe('texts', () => {
  it('pick the Ukrainian plural form by the number', () => {
    setLanguage('uk');
    expect(translate('count.sets', { count: 1 })).toBe('1 підхід');
    expect(translate('count.sets', { count: 3 })).toBe('3 підходи');
    expect(translate('count.sets', { count: 5 })).toBe('5 підходів');
    expect(translate('count.sets', { count: 11 })).toBe('11 підходів');
    expect(translate('count.sets', { count: 21 })).toBe('21 підхід');
    expect(translate('count.sets', { count: 22 })).toBe('22 підходи');
    setLanguage('en');
    expect(translate('count.sets', { count: 1 })).toBe('1 set');
    expect(translate('count.sets', { count: 2 })).toBe('2 sets');
  });

  it('write numbers with the decimal sign of the language', () => {
    expect(translate('unit.kg', { value: 62.5 })).toBe('62.5 kg');
    setLanguage('uk');
    expect(translate('unit.kg', { value: 62.5 })).toBe('62,5 кг');
    expect(translate('unit.kg', { value: 1200 })).toBe('1200 кг');
  });

  it('follow the chosen language', () => {
    setLanguage('uk');
    expect(currentLanguage()).toBe('uk');
    expect(document.documentElement.lang).toBe('uk');
    expect(translate('common.exercise')).toBe(uk['common.exercise']);
  });
});
