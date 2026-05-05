import type { Overview } from '../../api/types/dashboard';
import { formatFixed } from '../../format';
import { useI18n } from '../../i18n/i18n';

export function RankCard({ data }: { data: Overview }) {
  const { t } = useI18n();
  const highest = data.rankSteps.at(-1)?.minStrengthCoefficient ?? 0;
  return (
    <section className="card"><div className="card-body">
      <div className="d-flex flex-wrap justify-content-between gap-2">
        <div>
          <p className="eyebrow">{t('dashboard.rank')}</p>
          <h3 className="mb-1">{data.rankName}</h3>
          <p className="text-muted small mb-0">{t('dashboard.rankNote')}</p>
        </div>
        <span className="stat-value">{formatFixed(data.strengthCoefficient, 2)}<small> / {formatFixed(highest, 1)}</small></span>
      </div>
      <div className="meter" role="meter" aria-label={t('dashboard.rankScale')} aria-valuemin={0} aria-valuemax={100}
        aria-valuenow={Math.round(data.rankPositionPercent)}>
        <span style={{ width: `${data.rankPositionPercent.toFixed(1)}%` }}></span>
      </div>
      <details className="mt-3">
        <summary className="small text-muted">{t('dashboard.allRanks')}</summary>
        <div className="rank-grid">
          {data.rankSteps.map((rank) => (
            <div key={rank.name} className={`rank-item${rank.isCurrent ? ' current' : ''}`} aria-current={rank.isCurrent || undefined}>
              {t('dashboard.rankThreshold', { value: formatFixed(rank.minStrengthCoefficient, 1) })}<strong>{rank.name}</strong>
            </div>
          ))}
        </div>
      </details>
    </div></section>
  );
}
