import { screen } from '@testing-library/react';
import { expect, it } from 'vitest';
import { mockApi, renderRoutes } from '../../test/harness';
import { overview } from '../../test/fixtures';
import { DashboardPage } from './DashboardPage';

const routes = [{ path: '/', element: <DashboardPage /> }];

it('brings the week and the sessions together', async () => {
  mockApi({
    'GET /api/dashboard': overview,
  });
  renderRoutes(routes, '/');

  expect(await screen.findByText("Let's build, athlete.")).toBeInTheDocument();
  expect(screen.getByRole('heading', { level: 1 })).toHaveTextContent("Let's build, athlete.");
  expect(screen.getByRole('heading', { level: 2, name: 'Recent sessions' })).toBeInTheDocument();
  expect(screen.getByRole('img', { name: 'Weekly completion 66%' })).toBeInTheDocument();
  expect(screen.getByRole('link', { name: /Legs day/ })).toHaveAttribute('href', '/workouts/4');
});

it('greets a new athlete with empty sections', async () => {
  mockApi({
    'GET /api/dashboard': {
      ...overview, weightKg: null, todayNutrition: null, goals: [], recentWorkouts: [], plannedWorkoutsPerWeek: 0, feedItems: [],
    },
  });
  renderRoutes(routes, '/');

  expect(await screen.findByText('Your journal is ready.')).toBeInTheDocument();
  expect(screen.getByRole('img', { name: 'Weekly completion 0%' })).toBeInTheDocument();
});
