import { fireEvent, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { held, mockApi, renderPage, respond } from '../../test/harness';
import { NutritionPage } from './NutritionPage';

const entry = { caloriesKcal: 2500, proteinG: 140, fatG: 70, carbsG: 250 };

function day(date: string, logged: boolean, overrides: object = {}) {
  return {
    date, isLogged: logged, ...(logged ? entry : { caloriesKcal: 0, proteinG: 0, fatG: 0, carbsG: 0 }),
    recentLogs: [{ date: '2026-11-20', ...entry }, { date: '2026-11-18', ...entry, caloriesKcal: 2000 }],
    ...overrides,
  };
}

describe('nutrition journal', () => {
  it('opens a missed day, saves it and reloads the journal', async () => {
    let saved = false;
    const calls = mockApi({
      'GET /api/nutrition?date=2026-11-20': day('2026-11-20', true),
      'GET /api/nutrition?date=2026-11-18': () => day('2026-11-18', saved),
      'PUT /api/nutrition/days/2026-11-18': () => {
        saved = true;
        return null;
      },
    });
    renderPage('/nutrition', <NutritionPage />);
    const user = userEvent.setup();

    await user.click(await screen.findByRole('button', { name: 'Edit' }));
    expect(await screen.findByText('Nothing logged for this day yet.')).toBeInTheDocument();
    for (const [label, value] of [['Calories (kcal)', '1900'], ['Protein (g)', '120'], ['Fat (g)', '60'], ['Carbs (g)', '210.5']] as const)
      await user.type(screen.getByLabelText(label), value);
    await user.click(screen.getByRole('button', { name: 'Save' }));

    expect(await screen.findByText('Entry saved for Nov 18, 2026.')).toBeInTheDocument();
    expect(calls.find((c) => c.method === 'PUT')?.body).toEqual({ caloriesKcal: 1900, proteinG: 120, fatG: 60, carbsG: 210.5 });
    expect(await screen.findByRole('button', { name: 'Delete entry' })).toBeInTheDocument();
  });

  it('hides the form of the previous day while another day loads', async () => {
    const later = held(day('2026-11-18', true, { caloriesKcal: 1800 }));
    const calls = mockApi({
      'GET /api/nutrition?date=2026-11-20': day('2026-11-20', true),
      'GET /api/nutrition?date=2026-11-18': later.reply,
    });
    renderPage('/nutrition', <NutritionPage />);
    const user = userEvent.setup();

    await user.click(await screen.findByRole('button', { name: 'Edit' }));

    expect(screen.queryByRole('button', { name: 'Save' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Delete entry' })).not.toBeInTheDocument();
    expect(screen.getByRole('status')).toHaveTextContent('Loading');
    later.release();
    expect(await screen.findByLabelText('Calories (kcal)')).toHaveValue(1800);
    expect(calls.filter((c) => c.method !== 'GET')).toEqual([]);
  });

  it('keeps the date field while another day opens and skips the dates typing passes through', async () => {
    const calls = mockApi({
      'GET /api/nutrition?date=2026-11-20': day('2026-11-20', true),
      'GET /api/nutrition?date=2026-10-15': () => respond(500),
    });
    renderPage('/nutrition', <NutritionPage />);
    await screen.findByRole('button', { name: 'Save' });
    const date = screen.getByLabelText('Entry date');
    date.focus();

    for (const typed of ['0002-10-15', '0202-10-15', '2027-10-15', '2026-10-15']) fireEvent.change(date, { target: { value: typed } });

    expect(await screen.findByRole('alert')).toBeInTheDocument();
    expect(screen.getByLabelText('Entry date')).toBe(date);
    expect(date).toHaveFocus();
    expect(date).toHaveValue('2026-10-15');
    expect(calls.map((c) => c.url)).toEqual(['/api/nutrition?date=2026-11-20', '/api/nutrition?date=2026-10-15']);
    fireEvent.change(date, { target: { value: '2027-10-15' } });
    fireEvent.blur(date);
    expect(date).toHaveValue('2026-10-15');
  });

  it('moves to the new day when the athlete returns to a tab left open past midnight', async () => {
    mockApi({
      'GET /api/nutrition?date=2026-11-20': day('2026-11-20', true),
      'GET /api/nutrition?date=2026-11-21': day('2026-11-21', false),
    });
    renderPage('/nutrition', <NutritionPage />);
    expect(await screen.findByLabelText('Calories (kcal)')).toHaveValue(2500);

    // Half past midnight in Kyiv.
    vi.setSystemTime(new Date('2026-11-20T22:30:00Z'));
    fireEvent(document, new Event('visibilitychange'));

    expect(await screen.findByText('Nothing logged for this day yet.')).toBeInTheDocument();
    expect(screen.getByLabelText('Entry date')).toHaveValue('2026-11-21');
    expect(screen.getByLabelText('Entry date')).toHaveAttribute('max', '2026-11-21');
  });

  it('deletes an entry after confirmation', async () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    let deleted = false;
    mockApi({
      'GET /api/nutrition?date=2026-11-20': () => day('2026-11-20', !deleted),
      'DELETE /api/nutrition/days/2026-11-20': () => {
        deleted = true;
        return null;
      },
    });
    renderPage('/nutrition', <NutritionPage />);
    const user = userEvent.setup();

    await user.click(await screen.findByRole('button', { name: 'Delete entry' }));

    expect(await screen.findByText('Entry deleted.')).toBeInTheDocument();
    expect(window.confirm).toHaveBeenCalledWith('Delete the nutrition entry for Nov 20, 2026?');
    expect(await screen.findByText('Nothing logged for this day yet.')).toBeInTheDocument();
    expect(screen.getByLabelText('Calories (kcal)')).toHaveValue(null);
  });
});
