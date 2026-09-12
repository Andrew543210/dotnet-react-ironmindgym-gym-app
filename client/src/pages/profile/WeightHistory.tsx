import type { Profile } from '../../api/types/profile';
import { ResponsiveTable } from '../../components/ui';
import { formatDay, formatFixed } from '../../format';
import { useI18n } from '../../i18n/i18n';

const shortDay = { month: 'short', day: 'numeric' } as const;
const LOWEST_BAR_PERCENT = 15;
const MARGIN_KG = 2;
const SMALLEST_RANGE_KG = 4;

// The scale starts just under the lightest weight, so small changes stay visible; a flat history is not stretched.
function barScale(weights: number[]): (weightKg: number) => number {
  const minimum = Math.min(...weights) - MARGIN_KG;
  const range = Math.max(SMALLEST_RANGE_KG, Math.max(...weights) - minimum);
  return (weightKg) => LOWEST_BAR_PERCENT + ((weightKg - minimum) / range) * (100 - LOWEST_BAR_PERCENT);
}

export function WeightHistory({ entries }: { entries: Profile['weightHistory'] }) {
  const { t } = useI18n();
  const ordered = [...entries].sort((a, b) => a.date.localeCompare(b.date));
  const chart = barScale(ordered.map((entry) => entry.valueKg));
  const kg = (value: number) => t('unit.kg', { value: formatFixed(value, 1) });
  const first = ordered[0];
  const last = ordered.at(-1);

  return (
    <div className="card h-100"><div className="card-body">
      <h2 className="h4">{t('profile.history')}</h2>
      {!first || !last ? <p className="text-muted mb-0">{t('profile.historyEmpty')}</p> : (
        <>
          <div className="weight-bars" role="img" aria-label={t('profile.historyChart', { count: ordered.length })}>
            {ordered.map((entry) => (
              <div key={entry.date} className="weight-bar" style={{ height: `${chart(entry.valueKg).toFixed(1)}%` }}
                title={`${formatDay(entry.date, shortDay)}: ${kg(entry.valueKg)}`}></div>
            ))}
          </div>
          <div className="d-flex justify-content-between small text-muted mt-2">
            <span>{formatDay(first.date, shortDay)}</span>
            <span>{formatDay(last.date, shortDay)}</span>
          </div>
          <details className="mt-3">
            <summary>{t('profile.entries')}</summary>
            <ResponsiveTable label={t('profile.entries')}>
              <thead><tr><th>{t('common.date')}</th><th>{t('profile.weight')}</th></tr></thead>
              <tbody>
                {[...ordered].reverse().map((entry) => (
                  <tr key={entry.date}><td className="metric">{entry.date}</td><td className="metric">{kg(entry.valueKg)}</td></tr>
                ))}
              </tbody>
            </ResponsiveTable>
          </details>
        </>
      )}
    </div></div>
  );
}
