import { act, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { Layout } from '../../components/Layout';
import { benchPress, progressEntry, weightedPlank } from '../../test/fixtures';
import { held, mockApi, renderPage, renderRoutes, respond } from '../../test/harness';
import { ProgressPage } from './ProgressPage';
import { TrackExercisePage } from './TrackExercisePage';

it('loads the saved results, compares them while typing and saves both columns', async () => {
  const calls = mockApi({
    'GET /api/progress/catalog': [weightedPlank],
    'GET /api/progress/9': { initialValue1: 60, initialValue2: 10, currentValue1: 75, currentValue2: 10 },
    'PUT /api/progress/9': null,
  });
  renderPage('/progress/track', <TrackExercisePage />, '/progress/track?exerciseId=9');
  const user = userEvent.setup();

  expect(await screen.findByText('+15 sec duration; 0 kg load. Compare under similar conditions.')).toBeInTheDocument();
  const currentLoad = within(screen.getByRole('group', { name: 'Current results' })).getByLabelText('External load (kg)');
  await user.clear(currentLoad);
  await user.type(currentLoad, '12.5');
  expect(screen.getByText('+15 sec duration; +2.5 kg load. Compare under similar conditions.')).toBeInTheDocument();
  await user.click(screen.getByRole('button', { name: 'Set result' }));

  expect(await screen.findByText('Results saved. Your next session starts from here.')).toBeInTheDocument();
  expect(calls.filter((c) => c.method === 'PUT').map((c) => c.body)).toEqual([{ initialValue1: 60, initialValue2: 10, currentValue1: 75, currentValue2: 12.5 }]);
});

it('retries saved results that failed to load and refuses a strength pair out of range', async () => {
  let failing = true;
  mockApi({
    'GET /api/progress/catalog': [benchPress],
    'GET /api/progress/7': () => (failing ? respond(500) : null),
  });
  renderPage('/progress/track', <TrackExercisePage />, '/progress/track?exerciseId=7');
  const user = userEvent.setup();

  expect(await screen.findByText('Saved results are unavailable.')).toBeInTheDocument();
  failing = false;
  await user.click(screen.getByRole('button', { name: 'Retry' }));
  expect(await screen.findByText('Enter your baseline and latest result to compare them.')).toBeInTheDocument();

  const initial = within(screen.getByRole('group', { name: 'Initial results' }));
  const current = within(screen.getByRole('group', { name: 'Current results' }));
  await user.type(initial.getByLabelText('Load (kg)'), '60');
  await user.type(initial.getByLabelText('Reps'), '5');
  await user.type(current.getByLabelText('Load (kg)'), '70.25');
  await user.type(current.getByLabelText('Reps'), '6');
  await user.click(screen.getByRole('button', { name: 'Set result' }));
  expect(screen.getByText('Enter valid baseline and current results in both columns.')).toBeInTheDocument();

  await user.clear(current.getByLabelText('Load (kg)'));
  await user.type(current.getByLabelText('Load (kg)'), '70');
  expect(screen.getByText('+10 kg load; +1 reps. Compare under similar conditions.')).toBeInTheDocument();
});

describe('progress tracker', () => {
  it('updates a current result and deletes a tracker', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    let entries = [
      progressEntry(),
      progressEntry({ exerciseId: 9, exerciseName: 'Weighted Plank', muscleGroup: 'Core', muscleSubGroup: 'Abs', exerciseType: 'Timed', initialDurationSeconds: 60, initialWeightKg: 10, currentDurationSeconds: 90, currentWeightKg: 10 }),
    ];
    const calls = mockApi({
      'GET /api/progress': () => entries,
      'PUT /api/progress/7/current': null,
      'DELETE /api/progress/9': () => {
        entries = entries.filter((e) => e.exerciseId !== 9);
        return null;
      },
    });
    renderRoutes([{ element: <Layout />, children: [{ path: '/progress', element: <ProgressPage /> }] }], '/progress');
    const user = userEvent.setup();

    const plank = (await screen.findByText('Weighted Plank')).closest('.card') as HTMLElement;
    expect(within(plank).getByText('90')).toBeInTheDocument();
    const bench = screen.getByText('Flat Bench Press').closest('.card') as HTMLElement;
    await user.click(within(bench).getByRole('button', { name: 'Set Result' }));
    expect(within(bench).getByRole('alert')).toHaveTextContent('Enter both values.');
    await user.type(within(bench).getByLabelText('New weight in kg'), '72.5');
    await user.type(within(bench).getByLabelText('New reps'), '6');
    await user.click(within(bench).getByRole('button', { name: 'Set Result' }));
    await vi.waitFor(() => expect(calls.find((c) => c.method === 'PUT')?.body).toEqual({ weightKg: 72.5, reps: 6 }));

    await user.click(within(plank).getByRole('button', { name: 'Delete' }));
    expect(await screen.findByText('Progress tracker deleted.')).toBeInTheDocument();
    await vi.waitFor(() => expect(screen.queryByText('Weighted Plank')).not.toBeInTheDocument());
  });

  it('keeps a value typed while the latest result was being saved', async () => {
    const saved = held(null);
    mockApi({
      'GET /api/progress': [progressEntry()],
      'PUT /api/progress/7/current': saved.reply,
    });
    renderRoutes([{ element: <Layout />, children: [{ path: '/progress', element: <ProgressPage /> }] }], '/progress');
    const user = userEvent.setup();

    const bench = (await screen.findByText('Flat Bench Press')).closest('.card') as HTMLElement;
    await user.type(within(bench).getByLabelText('New weight in kg'), '72.5');
    await user.type(within(bench).getByLabelText('New reps'), '6');
    await user.click(within(bench).getByRole('button', { name: 'Set Result' }));
    await user.clear(within(bench).getByLabelText('New weight in kg'));
    await user.type(within(bench).getByLabelText('New weight in kg'), '75');
    act(() => saved.release());

    await vi.waitFor(() => expect(within(bench).getByLabelText('New reps')).toHaveValue(null));
    expect(within(bench).getByLabelText('New weight in kg')).toHaveValue(75);
  });

  it('invites the first tracker', async () => {
    mockApi({ 'GET /api/progress': [] });
    renderPage('/progress', <ProgressPage />);

    expect(await screen.findByText('No progress tracked yet. Choose “Add exercise progress” to start!')).toBeInTheDocument();
  });
});
