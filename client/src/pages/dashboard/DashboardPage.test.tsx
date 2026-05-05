import { screen } from '@testing-library/react';
import { expect, it } from 'vitest';
import { mockApi, renderRoutes } from '../../test/harness';
import { overview } from '../../test/fixtures';
import { DashboardPage } from './DashboardPage';

const routes = [{ path: '/', element: <DashboardPage /> }];

it('brings the week, rank, sessions and goals together', async () => {
  mockApi({
    'GET /api/dashboard': overview,
  });
  renderRoutes(routes, '/');

  expect(await screen.findByText("Let's build, athlete.")).toBeInTheDocument();
  expect(screen.getByRole('heading', { level: 1 })).toHaveTextContent("Let's build, athlete.");
  expect(screen.getByRole('heading', { level: 2, name: 'Recent sessions' })).toBeInTheDocument();
  expect(screen.getByRole('img', { name: 'Weekly completion 66%' })).toBeInTheDocument();
  expect(screen.getAllByText('Gym Centurion')).toHaveLength(2);
  expect(screen.getByRole('meter', { name: 'Position on the rank scale' })).toHaveAttribute('aria-valuenow', '60');
  expect(screen.getAllByText('Gym Centurion')[1]?.closest('.rank-item')).toHaveAttribute('aria-current', 'true');
  expect(screen.getByText('Noodle Nomad').closest('.rank-item')).not.toHaveAttribute('aria-current');
  expect(screen.getByRole('link', { name: /Legs day/ })).toHaveAttribute('href', '/workouts/4');
  expect(screen.getByText('Squat 120 kg')).toBeInTheDocument();
});

it('greets a new athlete with empty sections', async () => {
  mockApi({
    'GET /api/dashboard': {
      ...overview, weightKg: null, todayNutrition: null, goals: [], recentWorkouts: [], plannedWorkoutsPerWeek: 0, feedItems: [],
    },
  });
  renderRoutes(routes, '/');

  expect(await screen.findByText('Your journal is ready.')).toBeInTheDocument();
  expect(screen.getByText('Give your next session a direction.')).toBeInTheDocument();
  expect(screen.getByRole('img', { name: 'Weekly completion 0%' })).toBeInTheDocument();
});
