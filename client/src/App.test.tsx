import { render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import { App } from './App';
import { athlete, mockApi } from './test/harness';

function open(path: string) {
  window.history.replaceState(null, '', path);
  render(<App />);
}

describe('app', () => {
  it('saves the device language on an account that has none and shows unknown pages', async () => {
    const calls = mockApi({ 'GET /api/session': { ...athlete, language: null }, 'PUT /api/profile/language': null });
    open('/nowhere');

    expect(await screen.findByText('This page does not exist.')).toBeInTheDocument();
    await vi.waitFor(() => expect(calls.find((c) => c.url === '/api/profile/language')?.body).toEqual({ language: 'en' }));
  });
});
