import { Link } from 'react-router';
import type { Profile } from '../../api/types/profile';
import { Glyph, PageState } from '../../components/ui';
import { formatDay, formatFixed, localDay } from '../../format';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';
import { WeightForm } from './WeightForm';
import { WeightHistory } from './WeightHistory';

export function ProfilePage() {
  const { t } = useI18n();
  usePageTitle(t('profile.title'));
  const athlete = useAthlete();
  const { data, error, loading, reload } = useApi<Profile>('/api/profile');
  if (!data) return <PageState error={error} loading={loading} title={t('profile.heading')} />;

  const kg = (value: number | null) => (value === null ? '—' : t('unit.kg', { value: formatFixed(value, 1) }));
  const facts: [string, string][] = [
    [t('common.username'), data.username],
    [t('common.email'), data.email],
    [t('profile.age'), String(data.age)],
    [t('profile.rank'), data.rankName],
    [t('profile.strength'), formatFixed(data.strengthCoefficient, 2)],
    [t('profile.weight'), kg(data.weightKg)],
    [t('profile.height'), data.heightCm === null ? '—' : t('unit.cm', { value: formatFixed(data.heightCm, 1) })],
    [t('profile.weighedOn'), data.weighedOn ? formatDay(data.weighedOn) : '—'],
    [t('profile.bench'), kg(data.benchPressKg)],
    [t('profile.squat'), kg(data.squatKg)],
    [t('profile.deadlift'), kg(data.deadliftKg)],
  ];

  return (
    <>
      <div className="section-heading mt-0">
        <div>
          <p className="eyebrow">{t('profile.eyebrow')}</p>
          <h1 className="h2 mb-0">{t('profile.heading')}</h1>
        </div>
        <Link to="/profile/settings" className="btn btn-primary">{t('profile.edit')}</Link>
      </div>
      <div className="d-flex flex-wrap gap-2 mb-4">
        <Link className="btn btn-outline-secondary btn-sm" to="/profile/password">{t('profile.changePassword')}</Link>
        <a className="btn btn-outline-secondary btn-sm" href="/api/profile/export" download>{t('profile.export')} <Glyph>↓</Glyph></a>
      </div>
      <div className="row g-3 mb-4">
        <div className="col-md-6">
          <div className="card h-100"><div className="card-body">
            <dl className="mb-0">
              {facts.map(([label, value]) => (
                <div key={label} className="d-flex justify-content-between gap-3 py-1">
                  <dt className="text-muted fw-normal">{label}</dt>
                  <dd className="mb-0 metric text-end">{value}</dd>
                </div>
              ))}
            </dl>
            <Link to="/progress" className="btn btn-primary btn-sm mt-3">{t('profile.viewProgress')}</Link>
          </div></div>
        </div>
        <div className="col-md-6">
          <div className="card h-100"><div className="card-body">
            <div className="section-heading mt-0">
              <h2 className="h5 mb-0">{t('profile.awards')}</h2>
              <Link className="small text-muted" to="/awards">{t('profile.allAwards')} <Glyph>↗</Glyph></Link>
            </div>
            {data.achievements.length === 0
              ? <p className="text-muted mb-0">{t('profile.noAwards')}</p>
              : (
                <ul className="list-unstyled mb-0">
                  {data.achievements.map((award) => (
                    <li key={award.name} className="mb-2">
                      <strong>{award.name}</strong>
                      <div className="small text-muted">{award.conditionDescription} · {formatDay(localDay(award.achievedAt, athlete.timeZone))}</div>
                    </li>
                  ))}
                </ul>
              )}
          </div></div>
        </div>
      </div>
      <div className="row g-4">
        <div className="col-lg-5"><WeightForm onSaved={reload} /></div>
        <div className="col-lg-7"><WeightHistory entries={data.weightHistory} /></div>
      </div>
    </>
  );
}
