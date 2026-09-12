import { Link } from 'react-router';
import type { Overview } from '../../api/types/dashboard';
import { StatCard } from '../../components/StatCard';
import { Glyph } from '../../components/ui';
import { formatFixed } from '../../format';
import { useI18n } from '../../i18n/i18n';

function percentDone(completed: number, planned: number): number {
  return planned === 0 ? 0 : Math.min(100, Math.floor((completed * 100) / planned));
}

export function Summary({ data }: { data: Overview }) {
  const { t } = useI18n();
  const weeklyPercent = percentDone(data.completedThisWeek, data.plannedWorkoutsPerWeek);
  return (
    <div className="row g-3">
      <div className="col-6 col-xl-3">
        <StatCard label={t('dashboard.thisWeek')} value={data.completedThisWeek} unit={t('dashboard.weekPlan', { count: data.plannedWorkoutsPerWeek })}>
          <div className="meter" role="img" aria-label={t('dashboard.weeklyMeter', { percent: weeklyPercent })}><span style={{ width: `${weeklyPercent}%` }}></span></div>
        </StatCard>
      </div>
      <div className="col-6 col-xl-3">
        <StatCard label={t('dashboard.strength')} value={formatFixed(data.strengthCoefficient, 2)} unit={t('dashboard.timesBodyweight')} note={t('dashboard.strengthNote')} />
      </div>
      <div className="col-6 col-xl-3">
        <StatCard label={t('dashboard.bodyweight')} value={data.weightKg === null ? '—' : formatFixed(data.weightKg, 1)} unit={t('unit.kgShort')}
          note={<Link to="/profile">{t('dashboard.weighIn')} <Glyph>↗</Glyph></Link>} />
      </div>
      <div className="col-6 col-xl-3">
        <StatCard label={t('dashboard.sessions')} value={data.totalWorkouts} note={t('dashboard.sessionsNote')} />
      </div>
    </div>
  );
}
