import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { mockApi, renderPage } from '../../test/harness';
import { ProfilePage } from './ProfilePage';

const profile = {
  username: 'athlete', email: 'athlete@example.com', age: 24, rankName: 'Gym Centurion', strengthCoefficient: 3,
  weightKg: 80, heightCm: 180, weighedOn: '2026-11-19', benchPressKg: 60, squatKg: 80, deadliftKg: 100,
  weightHistory: [{ date: '2026-11-19', valueKg: 80.5 }, { date: '2026-11-18', valueKg: 81 }],
  achievements: [{ name: 'Fully Set', conditionDescription: 'Complete profile, anthropometry and setup', achievedAt: '2026-11-01T08:00:00Z' }],
};

describe('profile', () => {
  it('shows the account, body and awards and logs a weigh-in', async () => {
    const calls = mockApi({ 'GET /api/profile': profile, 'PUT /api/profile/weights/2026-11-20': null });
    renderPage('/profile', <ProfilePage />);
    const user = userEvent.setup();

    expect(await screen.findByText('Gym Centurion')).toBeInTheDocument();
    expect(screen.getByText('180.0 cm')).toBeInTheDocument();
    expect(screen.getByText('Fully Set')).toBeInTheDocument();
    expect(screen.getByRole('img', { name: 'Weight over your last 2 entries' })).toBeInTheDocument();

    await user.type(screen.getByLabelText('Weight (kg)'), '79.8');
    await user.click(screen.getByRole('button', { name: 'Save weight' }));

    expect(await screen.findByText('Weight saved for Nov 20, 2026.')).toBeInTheDocument();
    expect(calls.find((c) => c.method === 'PUT')?.body).toEqual({ weightKg: 79.8 });
    expect(calls.filter((c) => c.url === '/api/profile')).toHaveLength(2);
  });

  it('invites a first weigh-in when the history is empty', async () => {
    mockApi({ 'GET /api/profile': { ...profile, weightKg: null, heightCm: null, weighedOn: null, weightHistory: [], achievements: [] } });
    renderPage('/profile', <ProfilePage />);

    expect(await screen.findByText('Your first entry starts the story.')).toBeInTheDocument();
    expect(screen.getByText('No awards yet. Your first workout earns one.')).toBeInTheDocument();
  });
});
