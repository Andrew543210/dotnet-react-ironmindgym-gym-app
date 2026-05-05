import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { App } from './App';
import { athlete, mockApi, respond } from './test/harness';
import { overview } from './test/fixtures';

function open(path: string) {
  window.history.replaceState(null, '', path);
  render(<App />);
}

async function openOverview() {
  open('/');
  await screen.findByText("Let's build, athlete.");
  return userEvent.setup();
}

describe('app', () => {
  it('asks a new account to finish the setup and then opens the overview', async () => {
    let setupComplete = false;
    const calls = mockApi({
      'GET /api/session': () => ({ ...athlete, setupComplete }),
      'GET /api/setup': { splitTypes: [{ id: 1, name: 'Full-body' }, { id: 2, name: 'Upper-Lower' }], alreadyCompleted: false },
      'POST /api/setup': () => {
        setupComplete = true;
        return null;
      },
      'GET /api/dashboard': overview,
    });
    open('/');
    const user = userEvent.setup();

    expect(await screen.findByRole('heading', { name: 'Initial Setup' })).toBeInTheDocument();
    await user.type(await screen.findByLabelText('Weight (kg)'), '80');
    await user.type(screen.getByLabelText('Height (cm)'), '180');
    await user.selectOptions(screen.getByLabelText('Split type'), 'Upper-Lower');
    await user.click(screen.getByRole('button', { name: 'Save' }));

    expect(await screen.findByText('Initial setup data saved.')).toBeInTheDocument();
    expect(await screen.findByText("Let's build, athlete.")).toBeInTheDocument();
    expect(calls.find((c) => c.method === 'POST')?.body).toMatchObject({ weightKg: 80, heightCm: 180, splitTypeId: 2, workoutsPerWeek: 3 });
  });

  it('treats a session that already ended as signed out', async () => {
    mockApi({ 'GET /api/session': athlete, 'GET /api/dashboard': overview, 'POST /api/session/logout': () => respond(401) });
    const user = await openOverview();

    await user.click(screen.getByRole('button', { name: 'Sign out' }));

    expect(await screen.findByRole('heading', { name: 'Welcome back' })).toBeInTheDocument();
    expect(screen.queryByText(/Sign-out failed/)).not.toBeInTheDocument();
  });

  it('saves the device language on an account that has none and shows unknown pages', async () => {
    const calls = mockApi({ 'GET /api/session': { ...athlete, language: null }, 'PUT /api/profile/language': null });
    open('/nowhere');

    expect(await screen.findByText('This page does not exist.')).toBeInTheDocument();
    await vi.waitFor(() => expect(calls.find((c) => c.url === '/api/profile/language')?.body).toEqual({ language: 'en' }));
  });
});
