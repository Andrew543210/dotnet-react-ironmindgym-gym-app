import type { AwardProgress } from '../../api/types/statistics';
import { Glyph, PageState } from '../../components/ui';
import { formatNumber } from '../../format';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';

export function AwardsPage() {
  const { t } = useI18n();
  usePageTitle(t('awards.title'));
  const { data, error, loading } = useApi<AwardProgress[]>('/api/awards');
  if (!data) return <PageState error={error} loading={loading} title={t('awards.title')} />;

  return (
    <>
      <div className="section-heading mt-0">
        <h1 className="h2 mb-0">{t('awards.title')}</h1>
        <span className="text-muted small">{t('awards.summary', { unlocked: data.filter((a) => a.isUnlocked).length, total: data.length })}</span>
      </div>
      <p className="text-muted">{t('awards.intro')}</p>
      <div className="row g-3">
        {data.map((award) => <div key={award.code} className="col-md-6 col-lg-4"><AwardCard award={award} /></div>)}
      </div>
    </>
  );
}

function AwardCard({ award }: { award: AwardProgress }) {
  const { t } = useI18n();
  // Rounded down, so an award that is still locked never shows 100%.
  const percent = Math.floor(award.progressPercent);
  return (
    <div className="card h-100"><div className="card-body d-flex flex-column">
      <div className="d-flex justify-content-between align-items-start mb-2 gap-2">
        <h2 className="h5 mb-0">{award.name}</h2>
        {award.isUnlocked && <span className="badge text-bg-light" title={t('awards.unlocked')}><Glyph>✓</Glyph><span className="visually-hidden"> {t('awards.unlocked')}</span></span>}
      </div>
      <div className="small text-muted mb-3">{award.conditionDescription}</div>
      <div className="progress mb-2" role="progressbar" aria-label={award.name} aria-valuenow={percent} aria-valuemin={0} aria-valuemax={100}>
        <div className={`progress-bar ${award.isUnlocked ? 'bg-light' : 'bg-secondary'}`} style={{ width: `${percent}%` }}></div>
      </div>
      <div className={`small mt-auto${award.isNumeric ? '' : ' text-muted'}`}>
        {award.isNumeric
          ? t('awards.progress', { current: formatNumber(award.currentValue), target: formatNumber(award.targetValue), percent })
          : t('awards.nonNumeric')}
      </div>
    </div></div>
  );
}
