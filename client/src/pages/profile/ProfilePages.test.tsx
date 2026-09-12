import { screen } from '@testing-library/react';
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
  it('shows the account, body and awards', async () => {
    mockApi({ 'GET /api/profile': profile });
    renderPage('/profile', <ProfilePage />);

    expect(await screen.findByText('Gym Centurion')).toBeInTheDocument();
    expect(screen.getByText('180.0 cm')).toBeInTheDocument();
    expect(screen.getByText('Fully Set')).toBeInTheDocument();
  });

  it('says so when there are no awards yet', async () => {
    mockApi({ 'GET /api/profile': { ...profile, weightKg: null, heightCm: null, weighedOn: null, weightHistory: [], achievements: [] } });
    renderPage('/profile', <ProfilePage />);

    expect(await screen.findByText('No awards yet. Your first workout earns one.')).toBeInTheDocument();
  });
});
