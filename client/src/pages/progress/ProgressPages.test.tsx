import { screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { Layout } from '../../components/Layout';
import { progressEntry } from '../../test/fixtures';
import { mockApi, renderPage, renderRoutes } from '../../test/harness';
import { ProgressPage } from './ProgressPage';

describe('progress tracker', () => {
  it('shows and deletes a tracker', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    let entries = [
      progressEntry(),
      progressEntry({ exerciseId: 9, exerciseName: 'Weighted Plank', muscleGroup: 'Core', muscleSubGroup: 'Abs', exerciseType: 'Timed', initialDurationSeconds: 60, initialWeightKg: 10, currentDurationSeconds: 90, currentWeightKg: 10 }),
    ];
    mockApi({
      'GET /api/progress': () => entries,
      'DELETE /api/progress/9': () => {
        entries = entries.filter((e) => e.exerciseId !== 9);
        return null;
      },
    });
    renderRoutes([{ element: <Layout />, children: [{ path: '/progress', element: <ProgressPage /> }] }], '/progress');
    const user = userEvent.setup();

    const plank = (await screen.findByText('Weighted Plank')).closest('.card') as HTMLElement;
    expect(within(plank).getByText('90')).toBeInTheDocument();

    await user.click(within(plank).getByRole('button', { name: 'Delete' }));
    expect(await screen.findByText('Progress tracker deleted.')).toBeInTheDocument();
    await vi.waitFor(() => expect(screen.queryByText('Weighted Plank')).not.toBeInTheDocument());
  });

  it('invites the first tracker', async () => {
    mockApi({ 'GET /api/progress': [] });
    renderPage('/progress', <ProgressPage />);

    expect(await screen.findByText('No progress tracked yet. Choose “Add exercise progress” to start!')).toBeInTheDocument();
  });
});
