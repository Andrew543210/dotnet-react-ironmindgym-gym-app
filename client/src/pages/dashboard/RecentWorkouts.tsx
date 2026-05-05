import { Link } from 'react-router';
import type { WorkoutListItem } from '../../api/types/common';
import { EmptyState } from '../../components/ui';
import { localFormat } from '../../format';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';

export function RecentWorkouts({ workouts }: { workouts: WorkoutListItem[] }) {
  const { t } = useI18n();
  const athlete = useAthlete();
  return (
    <div className="card"><div className="card-body">
      {workouts.length === 0 && <EmptyState title={t('dashboard.emptyTitle')}>{t('dashboard.emptyText')}</EmptyState>}
      {workouts.map((session) => <SessionRow key={session.id} session={session} timeZone={athlete.timeZone} />)}
    </div></div>
  );
}

function SessionRow({ session, timeZone }: { session: WorkoutListItem; timeZone: string }) {
  const { t } = useI18n();
  return (
    <Link className="session-row" to={`/workouts/${session.id}`}>
      <span className="session-date">
        {localFormat(session.sessionDate, timeZone, { day: '2-digit' })}
        <small>{localFormat(session.sessionDate, timeZone, { month: 'short' })}</small>
      </span>
      <span>
        <strong>{session.name}</strong>
        <small>{t('count.minutes', { count: session.durationMinutes })} · {localFormat(session.sessionDate, timeZone, { weekday: 'short' })}</small>
      </span>
      <span className="ms-auto text-muted" aria-hidden="true">↗</span>
    </Link>
  );
}
