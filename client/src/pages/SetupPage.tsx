import { useState, type SubmitEvent } from 'react';
import { Navigate, useNavigate } from 'react-router';
import { api } from '../api/client';
import type { SetupForm } from '../api/types/profile';
import { NumberField, SelectField } from '../components/Field';
import { ErrorAlert, PageState } from '../components/ui';
import { flash } from '../flash';
import { deviceTimeZone } from '../format';
import { athleteNumbers, numbersOf, textFields } from '../forms';
import { useAction, useApi, usePageTitle } from '../hooks';
import { useI18n, type MessageKey } from '../i18n/i18n';
import { useSession } from '../session';

const lifts: { name: 'benchPressKg' | 'squatKg' | 'deadliftKg'; label: MessageKey }[] = [
  { name: 'benchPressKg', label: 'setup.bench' },
  { name: 'squatKg', label: 'setup.squat' },
  { name: 'deadliftKg', label: 'setup.deadlift' },
];

export function SetupPage() {
  const { t } = useI18n();
  usePageTitle(t('setup.title'));
  const { refresh } = useSession();
  const navigate = useNavigate();
  const { data, error: loadError, loading } = useApi<SetupForm>('/api/setup');
  const [form, setForm] = useState({
    weightKg: '', heightCm: '', benchPressKg: '0', squatKg: '0', deadliftKg: '0', workoutsPerWeek: '3', splitTypeId: '',
  });
  const { busy, error, run } = useAction();

  if (!data) return <PageState error={loadError} loading={loading} title={t('setup.title')} />;
  if (data.alreadyCompleted) return <Navigate to="/" replace />;
  const splitTypeId = form.splitTypeId || String(data.splitTypes[0]?.id ?? '');

  const field = textFields(form, setForm);

  function submit(event: SubmitEvent) {
    event.preventDefault();
    void run(async () => {
      await api.post('/api/setup', {
        ...numbersOf(form, athleteNumbers),
        splitTypeId: Number(splitTypeId),
        timeZone: deviceTimeZone() || null,
      });
      await refresh();
      void navigate('/', { replace: true, state: flash({ key: 'setup.saved' }) });
    });
  }

  return (
    <>
      <h1 className="h2">{t('setup.title')}</h1>
      <p className="text-muted">{t('setup.intro')}</p>
      <form className="row g-3" onSubmit={submit}>
        <ErrorAlert error={error} />
        <NumberField {...field('weightKg')} label={t('setup.weight')} column="col-6 col-md-3" step={0.1} min={30} max={250} required />
        <NumberField {...field('heightCm')} label={t('setup.height')} column="col-6 col-md-3" step={0.1} min={120} max={230} required />
        <div className="col-12">
          <p className="form-text mb-0" id="liftHint">{t('setup.liftHint')}</p>
        </div>
        {lifts.map((lift) => (
          <NumberField key={lift.name} {...field(lift.name)} label={t(lift.label)} column="col-12 col-sm-4 col-md-2"
            step={0.5} min={0} max={500} required aria-describedby="liftHint" />
        ))}
        <NumberField {...field('workoutsPerWeek')} label={t('setup.workoutsPerWeek')} column="col-6 col-md-4" min={1} max={7} required />
        <SelectField {...field('splitTypeId')} value={splitTypeId} label={t('setup.splitType')} column="col-12 col-md-8" required>
          {data.splitTypes.map((split) => <option key={split.id} value={split.id}>{split.name}</option>)}
        </SelectField>
        <div className="col-12">
          <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? t('common.saving') : t('common.save')}</button>
        </div>
      </form>
    </>
  );
}
