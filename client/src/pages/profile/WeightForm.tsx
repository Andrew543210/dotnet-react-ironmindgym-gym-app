import { useState, type SubmitEvent } from 'react';
import { api } from '../../api/client';
import { Field, NumberField } from '../../components/Field';
import { ErrorAlert } from '../../components/ui';
import { formatDay } from '../../format';
import { useAction } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useToday } from '../../session';

export function WeightForm({ onSaved }: { onSaved: () => void }) {
  const { t } = useI18n();
  const today = useToday();
  const [weightKg, setWeightKg] = useState('');
  const [chosenDate, setChosenDate] = useState<string>();
  const date = chosenDate ?? today;
  // The day, not the sentence: the sentence follows a change of the interface language.
  const [saved, setSaved] = useState<string>();
  const { busy, error, run } = useAction();

  function submit(event: SubmitEvent) {
    event.preventDefault();
    setSaved(undefined);
    void run(async () => {
      await api.put(`/api/profile/weights/${date}`, { weightKg: Number(weightKg) });
      setSaved(date);
      setWeightKg((current) => (current === weightKg ? '' : current));
      onSaved();
    });
  }

  return (
    <div className="card h-100"><div className="card-body">
      <p className="eyebrow">{t('profile.logEyebrow')}</p>
      <h2 className="h4">{t('profile.logHeading')}</h2>
      <p className="text-muted small">{t('profile.logHint')}</p>
      <form className="row g-3" onSubmit={submit}>
        <ErrorAlert error={error} />
        {saved && <div className="alert alert-success" role="status">{t('profile.weightSaved', { date: formatDay(saved) })}</div>}
        <NumberField id="weightKg" label={t('field.weightKg')} column="col-6" step={0.1} min={30} max={250} required
          value={weightKg} onChange={(e) => setWeightKg(e.target.value)} />
        <Field id="weightDate" label={t('common.date')} column="col-6" type="date" required max={today}
          value={date} onChange={(e) => setChosenDate(e.target.value)} />
        <div className="col-12">
          <button className="btn btn-primary" type="submit" disabled={busy}>{busy ? t('common.saving') : t('profile.saveWeight')}</button>
        </div>
      </form>
    </div></div>
  );
}
