import { useState, type SubmitEvent } from 'react';
import { api, FormError } from '../../api/client';
import type { ProgressEntry } from '../../api/types/progress';
import { ErrorAlert } from '../../components/ui';
import { useAction } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { measures } from './measures';

export function QuickUpdate({ entry, onSaved }: { entry: ProgressEntry; onSaved: () => void }) {
  const { t } = useI18n();
  const [first, setFirst] = useState('');
  const [second, setSecond] = useState('');
  const save = useAction();
  const [firstMeasure, secondMeasure] = measures[entry.exerciseType];

  function submit(event: SubmitEvent) {
    event.preventDefault();
    if (!first || !second) {
      save.setError(new FormError({ key: 'progress.bothValues' }));
      return;
    }
    void save.run(async () => {
      await api.put(`/api/progress/${entry.exerciseId}/current`, {
        [firstMeasure.field]: Number(first), [secondMeasure.field]: Number(second),
      });
      // A value typed while the request was out is the next one; only the values that were sent are cleared.
      setFirst((value) => (value === first ? '' : value));
      setSecond((value) => (value === second ? '' : value));
      onSaved();
    });
  }

  return (
    <form className="mt-2 mb-3 px-2 border-top pt-2" onSubmit={submit} noValidate>
      <h4 className="h6 small fw-bold text-uppercase">{t('progress.update')}</h4>
      <ErrorAlert error={save.error} />
      <div className="input-group input-group-sm">
        <input type="number" className="form-control" step={firstMeasure.limits.step} aria-label={t(firstMeasure.newLabel)}
          placeholder={t(firstMeasure.newPlaceholder)} value={first} onChange={(e) => setFirst(e.target.value)} />
        <input type="number" className="form-control" step={secondMeasure.limits.step} aria-label={t(secondMeasure.newLabel)}
          placeholder={t(secondMeasure.newPlaceholder)} value={second} onChange={(e) => setSecond(e.target.value)} />
        <button type="submit" className="btn btn-primary" disabled={save.busy}>{t('progress.setResult')}</button>
      </div>
    </form>
  );
}
