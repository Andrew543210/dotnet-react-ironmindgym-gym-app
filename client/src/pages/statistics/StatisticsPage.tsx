import { Children, type ReactNode } from 'react';
import { Link } from 'react-router';
import type { Statistics } from '../../api/types/statistics';
import { StatCard } from '../../components/StatCard';
import { EmptyState, Glyph, PageState } from '../../components/ui';
import { formatNumber } from '../../format';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { RecordsTable } from './RecordsTable';

function StatRow({ columns = 3, children }: { columns?: 2 | 3; children: ReactNode }) {
  const width = columns === 2 ? 'col-md-6' : 'col-md-4';
  return <div className="row g-3 mb-4">{Children.map(children, (child) => <div className={width}>{child}</div>)}</div>;
}

export function StatisticsPage() {
  const { t } = useI18n();
  usePageTitle(t('statistics.title'));
  const { data, error, loading } = useApi<Statistics>('/api/statistics');
  if (!data) return <PageState error={error} loading={loading} title={t('statistics.heading')} />;
  const volume = t('statistics.volumeUnit');
  const minutes = t('unit.minShort');

  return (
    <>
      <h1 className="h2">{t('statistics.heading')}</h1>
      <p className="small text-muted">{t('statistics.note')}</p>
      <StatRow>
        <StatCard label={t('statistics.workouts')} value={data.workoutsCompleted} />
        <StatCard label={t('statistics.time')} value={data.totalWorkoutMinutes} unit={minutes} />
        <StatCard label={t('statistics.avgDuration')} value={formatNumber(data.avgWorkoutDurationMinutes)} unit={minutes} />
      </StatRow>
      <StatRow>
        <StatCard label={t('statistics.streak')} value={t('count.days', { count: data.longestStreak })} />
        <StatCard label={t('statistics.monthVolume')} value={formatNumber(data.monthlyTotalTonnage)} unit={volume} />
        <StatCard label={t('statistics.avgRest')} value={data.avgRestSeconds} unit={t('unit.secShort')} />
      </StatRow>
      <StatRow columns={2}>
        <StatCard label={t('statistics.bestChange')} value={`${formatNumber(data.bestProgressPercent)}%`}
          note={data.bestProgressExercise ?? t('statistics.bestChangeNone')} />
        <StatCard label={t('statistics.awards')} value={data.totalAwardsCount} note={<Link to="/awards">{t('profile.allAwards')} <Glyph>↗</Glyph></Link>} />
      </StatRow>

      <h2 className="h4 mt-5 mb-3">{t('statistics.volumeHeading')}</h2>
      <StatRow>
        <StatCard label={t('statistics.totalVolume')} value={formatNumber(data.totalVolume)} unit={volume} note={t('statistics.totalVolumeNote')} />
        <StatCard label={t('statistics.sets')} value={data.totalSetsCount} note={t('statistics.setsNote')} />
        <StatCard label={t('statistics.setsPerWorkout')} value={formatNumber(data.avgSetsPerWorkout)} note={t('statistics.setsPerWorkoutNote')} />
      </StatRow>
      <StatRow>
        <StatCard label={t('statistics.unique')} value={data.uniqueExercisesCount} note={t('statistics.uniqueNote')} />
        <StatCard label={t('statistics.month')} value={data.exercisesThisMonth} note={t('statistics.monthNote')} />
        <StatCard label={t('statistics.frequency')} value={formatNumber(data.avgWeeklyWorkouts)} note={t('statistics.frequencyNote')} />
      </StatRow>

      <StatRow columns={2}>
        <div>
          <h2 className="h4 mb-3">{t('statistics.weekHeading')}</h2>
          <StatCard label={t('statistics.weekVolume')} value={formatNumber(data.last7DaysVolume)} unit={volume}
            note={`${t('count.workouts', { count: data.last7DaysWorkouts })} · ${t('unit.min', { value: data.last7DaysMinutes })}`} />
        </div>
        <div>
          <h2 className="h4 mb-3">{t('statistics.favoriteHeading')}</h2>
          <StatCard label={t('statistics.favorite')} value={data.favoriteExerciseName ?? '—'}
            note={data.favoriteExerciseName ? t('statistics.favoriteCount', { count: data.favoriteExerciseCount }) : t('statistics.favoriteNone')} />
        </div>
      </StatRow>

      <div className="section-heading">
        <h2 className="h4">{t('statistics.recentRecords')}</h2>
        <Link className="small text-muted" to="/statistics/records">{t('statistics.allRecords')}</Link>
      </div>
      <p className="small text-muted">{t('statistics.recordsNote')}</p>
      {data.recentRecords.length === 0
        ? <EmptyState title={t('statistics.noRecords')}><Link to="/workouts/new">{t('dashboard.start')}</Link></EmptyState>
        : <RecordsTable records={data.recentRecords} grouped={false} />}
    </>
  );
}
