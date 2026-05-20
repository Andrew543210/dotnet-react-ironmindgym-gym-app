import { act, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { athlete, held, mockApi, renderPage, renderRoutes, respond } from '../../test/harness';
import { DRAFT_ID, loggedSet, workout } from '../../test/fixtures';
import { WorkoutDetailsPage } from './WorkoutDetailsPage';
import { WorkoutHistoryPage } from './WorkoutHistoryPage';

describe('workout history', () => {
  it('pages through the sessions and offers to resume an unsaved workout', async () => {
    localStorage.setItem(`ironmind-workout-${athlete.id}`, JSON.stringify({
      draftId: DRAFT_ID, startedAt: Date.now(), savedAt: Date.now(), settings: {},
      sets: [loggedSet],
    }));
    const session = (id: number) => ({ id, name: `Session ${id}`, sessionDate: '2026-11-19T17:00:00Z', durationMinutes: 45 });
    const pageTwo = held({ sessions: [session(2)], page: 2, hasOlderSessions: false });
    mockApi({
      'GET /api/workouts?page=1': { sessions: [session(1)], page: 1, hasOlderSessions: true },
      'GET /api/workouts?page=2': pageTwo.reply,
    });
    renderPage('/workouts', <WorkoutHistoryPage />);
    const user = userEvent.setup();

    expect(await screen.findByText('You have an unsaved workout with 1 set.')).toBeInTheDocument();
    expect(await screen.findByText(/Session 1/)).toBeInTheDocument();
    expect(screen.getByText('2026-11-19 19:00')).toBeInTheDocument();
    await user.click(screen.getByRole('link', { name: 'Older' }));
    expect(await screen.findByText('Loading…')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Older' })).toHaveAttribute('href', '/workouts?page=2');
    act(() => pageTwo.release());

    expect(await screen.findByText(/Session 2/)).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Older' })).not.toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Newer' })).toHaveAttribute('href', '/workouts');
  });

  it('says when there are no workouts', async () => {
    mockApi({ 'GET /api/workouts?page=1': { sessions: [], page: 1, hasOlderSessions: false } });
    renderPage('/workouts', <WorkoutHistoryPage />);

    expect(await screen.findByText('No workouts yet. Start a workout to log your first sets.')).toBeInTheDocument();
  });
});

describe('workout details', () => {
  it('shows each exercise type in its own units with the session summary', async () => {
    mockApi({ 'GET /api/workouts/4': workout });
    renderPage('/workouts/:id', <WorkoutDetailsPage />, '/workouts/4');

    expect(await screen.findByText('Notes: Felt strong')).toBeInTheDocument();
    const squat = screen.getByRole('heading', { name: 'Barbell Back Squat' }).parentElement!;
    expect(within(squat).getByRole('columnheader', { name: 'Type' })).toBeInTheDocument();
    expect(within(squat).getByText('100 kg')).toBeInTheDocument();
    const rowing = screen.getByRole('heading', { name: 'Rowing Machine' }).parentElement!;
    expect(within(rowing).getByText('6/10')).toBeInTheDocument();
    expect(within(rowing).getByRole('columnheader', { name: 'Type' })).toBeInTheDocument();
    expect(within(screen.getByRole('heading', { name: 'Weighted Plank' }).parentElement!).getByText('10 kg')).toBeInTheDocument();
    expect(screen.getByText('New record')).toBeInTheDocument();
    expect(screen.getByText('No added load')).toBeInTheDocument();
    expect(screen.getByText('105.3%')).toBeInTheDocument();
  });

  it('shows that a workout does not exist', async () => {
    mockApi({ 'GET /api/workouts/99': () => respond(404) });
    renderRoutes([{ path: '/workouts/:id', element: <WorkoutDetailsPage /> }], '/workouts/99');

    expect(await screen.findByRole('alert')).toHaveTextContent('Not found. It may have been deleted.');
  });
});
