import { useState, type SubmitEvent } from 'react';
import { Link, useNavigate } from 'react-router';
import { api } from '../../api/client';
import type { ProfileSettings, SettingsPage } from '../../api/types/profile';
import { Field, NumberField, SelectField } from '../../components/Field';
import { ErrorAlert, PageState } from '../../components/ui';
import { flash } from '../../flash';
import { deviceTimeZone } from '../../format';
import { USERNAME_PATTERN, athleteNumbers, numbersOf, optionalNumbersOf, textFields } from '../../forms';
import { useAction, useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useSession } from '../../session';

type SettingsForm = Record<keyof ProfileSettings, string>;

const requiredNumbers = ['age', 'splitTypeId', ...athleteNumbers] as const;
const optionalNumbers = ['calorieTarget', 'proteinTarget', 'fatTarget', 'carbsTarget'] as const;

function toForm(settings: ProfileSettings): SettingsForm {
  return Object.fromEntries(Object.entries(settings).map(([key, value]) => [key, value === null ? '' : String(value)])) as SettingsForm;
}

export function ProfileSettingsPage() {
  const { t } = useI18n();
  usePageTitle(t('settings.title'));
  const { refresh } = useSession();
  const navigate = useNavigate();
  const { data, error: loadError, loading } = useApi<SettingsPage>('/api/profile/settings');
  const [edited, setEdited] = useState<SettingsForm>();
  const { busy, error, run } = useAction();
  if (!data) return <PageState error={loadError} loading={loading} title={t('settings.title')} />;
  const form = edited ?? toForm(data.settings);

  const field = textFields(form, setEdited);

  function submit(event: SubmitEvent) {
    event.preventDefault();
    void run(async () => {
      await api.put('/api/profile/settings', {
        username: form.username.trim(),
        timeZone: form.timeZone.trim() || null,
        energyEquation: form.energyEquation,
        ...numbersOf(form, requiredNumbers),
        ...optionalNumbersOf(form, optionalNumbers),
      });
      await refresh();
      void navigate('/profile', { state: flash({ key: 'settings.saved' }) });
    });
  }

  return (
    <>
      <p className="eyebrow">{t('settings.eyebrow')}</p>
      <h1 className="h2">{t('settings.title')}</h1>
      <form className="row g-4" onSubmit={submit}>
        <div className="col-12"><ErrorAlert error={error} /></div>
        <div className="col-lg-6">
          <div className="card h-100"><div className="card-body">
            <h2 className="h4">{t('settings.about')}</h2>
            <Field {...field('username')} label={t('common.username')} column="mb-3" required minLength={2} maxLength={50} pattern={USERNAME_PATTERN} autoComplete="nickname" />
            <div className="row g-3 mb-3"><NumberField {...field('age')} label={t('profile.age')} column="col-6" min={12} max={100} required /></div>
            <div className="mb-3">
              <label htmlFor="timeZone" className="form-label">{t('settings.timeZone')}</label>
              <div className="input-group">
                <input {...field('timeZone')} className="form-control" placeholder={t('settings.timeZonePlaceholder')} maxLength={64}
                  autoComplete="off" autoCapitalize="off" spellCheck={false} aria-describedby="timeZoneHint" />
                <button type="button" className="btn btn-outline-secondary" onClick={() => setEdited({ ...form, timeZone: deviceTimeZone() })}>
                  {t('settings.useDevice')}
                </button>
              </div>
              <p className="form-text small text-muted mb-0" id="timeZoneHint">{t('settings.timeZoneHint')}</p>
            </div>
            <div className="row g-3">
              <NumberField {...field('weightKg')} label={t('field.weightKg')} column="col-6" step={0.1} min={30} max={250} required />
              <NumberField {...field('heightCm')} label={t('field.heightCm')} column="col-6" step={0.1} min={120} max={230} required />
            </div>
          </div></div>
        </div>
        <div className="col-lg-6">
          <div className="card h-100"><div className="card-body">
            <h2 className="h4">{t('settings.training')}</h2>
            <SelectField {...field('splitTypeId')} label={t('settings.split')} column="mb-3" required>
              {data.splitTypes.map((split) => <option key={split.id} value={split.id}>{split.name}</option>)}
            </SelectField>
            <div className="row g-3 mb-3"><NumberField {...field('workoutsPerWeek')} label={t('settings.sessions')} column="col-6" min={1} max={7} required /></div>
            <p className="text-muted small">{t('settings.liftsHint')}</p>
            <div className="row g-3">
              <NumberField {...field('benchPressKg')} label={t('settings.bench')} column="col-4" step={0.5} min={0} max={500} required />
              <NumberField {...field('squatKg')} label={t('settings.squat')} column="col-4" step={0.5} min={0} max={500} required />
              <NumberField {...field('deadliftKg')} label={t('settings.deadlift')} column="col-4" step={0.5} min={0} max={500} required />
            </div>
          </div></div>
        </div>
        <div className="col-12">
          <div className="card"><div className="card-body">
            <h2 className="h4">{t('settings.nutrition')}</h2>
            <p className="text-muted small">{t('settings.nutritionHint')}</p>
            <div className="row g-3">
              <SelectField {...field('energyEquation')} label={t('settings.equation')} column="col-md-4">
                <option value="None">{t('settings.equationNone')}</option>
                <option value="Male">{t('settings.equationMale')}</option>
                <option value="Female">{t('settings.equationFemale')}</option>
              </SelectField>
              <NumberField {...field('calorieTarget')} label={t('field.caloriesKcal')} column="col-6 col-md-2" min={500} max={10000} />
              <NumberField {...field('proteinTarget')} label={t('field.proteinG')} column="col-6 col-md-2" min={1} max={1000} />
              <NumberField {...field('fatTarget')} label={t('field.fatG')} column="col-6 col-md-2" min={1} max={1000} />
              <NumberField {...field('carbsTarget')} label={t('field.carbsG')} column="col-6 col-md-2" min={1} max={2000} />
            </div>
          </div></div>
        </div>
        <div className="col-12 d-flex gap-2">
          <button className="btn btn-primary" type="submit" disabled={busy}>{busy ? t('common.saving') : t('settings.submit')}</button>
          <Link className="btn btn-outline-secondary" to="/profile">{t('settings.cancel')}</Link>
        </div>
      </form>
    </>
  );
}
