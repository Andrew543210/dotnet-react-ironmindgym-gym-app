import { describe, expect, it, vi } from 'vitest';
import { setLanguage } from '../i18n/language';
import { uk } from '../i18n/uk';
import { api, errorMessages } from './client';

describe('api', () => {
  it('reports a lost connection in plain words', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Failed to fetch')));
    await expect(api.get('/api/dashboard')).rejects.toThrow('No connection to the server.');
  });

  it('passes a cancelled request on as cancelled, not as a lost connection', async () => {
    const aborted = new DOMException('The operation was aborted.', 'AbortError');
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(aborted));
    const controller = new AbortController();
    controller.abort();

    await expect(api.get('/api/dashboard', { signal: controller.signal })).rejects.toBe(aborted);
  });

  it('words its own messages when they are shown, so they follow a change of language', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Failed to fetch')));
    const offline = await api.get('/api/dashboard').catch((e: unknown) => e);

    setLanguage('uk');

    expect(errorMessages(offline)).toEqual([uk['errors.offline']]);
  });
});
