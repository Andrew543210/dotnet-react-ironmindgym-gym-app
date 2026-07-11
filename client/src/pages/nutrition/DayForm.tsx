import { useState, type SubmitEvent } from 'react';
import { api } from '../../api/client';
import type { Intake } from '../../api/types/common';
import type { NutritionDay } from '../../api/types/nutrition';
import { NumberField } from '../../components/Field';
import { ErrorAlert } from '../../components/ui';
import { formatDay } from '../../format';
import { numbersOf, textFields } from '../../forms';
import { useAction } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { macros } from './macros';

export interface DayChange {
  day: string;
  deleted: boolean;
}

export function DayForm({ day, onChanged }: { day: NutritionDay; onChanged: (change: DayChange) => void }) {
  const { t } = useI18n();
  const [form, setForm] = useState(() => Object.fromEntries(
    macros.map((m) => [m.field, day.isLogged ? String(day[m.field]) : '']),
  ) as Record<keyof Intake, string>);
  const { busy, error, run } = useAction();

  function submit(event: SubmitEvent) {
    event.preventDefault();
    void run(async () => {
      await api.put(`/api/nutrition/days/${day.date}`, numbersOf(form, macros.map((m) => m.field)));
      onChanged({ day: day.date, deleted: false });
    });
  }

  function remove() {
    if (!window.confirm(t('nutrition.confirmDelete', { date: formatDay(day.date) }))) return;
    void run(async () => {
      await api.delete(`/api/nutrition/days/${day.date}`);
      onChanged({ day: day.date, deleted: true });
    });
  }

  const field = textFields(form, setForm);
  return (
    <form className="row g-3" onSubmit={submit}>
      <ErrorAlert error={error} />
      {macros.map((macro) => (
        <NumberField key={macro.field} {...field(macro.field)} label={t(macro.label)} column="col-6 col-md-3" step="any" min={0} max={macro.max} required />
      ))}
      <div className="col-12 d-flex flex-wrap gap-2">
        <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? t('common.saving') : t('common.save')}</button>
        {day.isLogged && <button type="button" className="btn btn-outline-danger" disabled={busy} onClick={remove}>{t('nutrition.delete')}</button>}
      </div>
    </form>
  );
}
