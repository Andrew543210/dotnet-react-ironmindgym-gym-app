import { act, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { athlete, held, mockApi, renderPage } from '../../test/harness';
import { DRAFT_ID, loggedSet } from '../../test/fixtures';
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
