import type { ExerciseType } from '../../api/types/common';
import type { ExerciseStat, WorkoutDetails } from '../../api/types/workouts';
import { ResponsiveTable } from '../../components/ui';
import { formatNumber, localDateTime } from '../../format';
import { useI18n, type PlainKey, type Translate } from '../../i18n/i18n';
import { useAthlete } from '../../session';

type Performed = WorkoutDetails['exercises'][number];

const resultColumns: Record<ExerciseType, [PlainKey, PlainKey]> = {
  StrengthTraining: ['workout.load', 'workout.reps'],
  Cardio: ['workout.durationColumn', 'workout.effort'],
  Timed: ['workout.durationColumn', 'workout.load'],
};

function resultCells(set: Performed['sets'][number], type: ExerciseType, t: Translate): [string, string | number] {
  const load = t('unit.kg', { value: set.weightKg });
  const duration = t('unit.sec', { value: set.durationSeconds });
  switch (type) {
    case 'StrengthTraining': return [load, set.reps];
    case 'Cardio': return [duration, `${set.intensity}/10`];
    case 'Timed': return [duration, load];
  }
}

function recordText(stat: ExerciseStat): PlainKey | null {
  if (!stat.tracksLoad) return null;
  if (stat.isNewRecord) return 'workout.newRecord';
  return stat.heaviestLoadKg === 0 ? 'workout.noLoad' : 'workout.noNewRecord';
}

export function WorkoutSessionView({ workout }: { workout: WorkoutDetails }) {
  const { t } = useI18n();
  const { timeZone } = useAthlete();
  return (
    <>
      <div className="card mb-3"><div className="card-body">
        <h2 className="h5">{workout.name}</h2>
        <div>{t('workout.date')} <span className="metric">{localDateTime(workout.sessionDate, timeZone)}</span></div>
        <div>{t('workout.duration')} <span className="metric">{t('unit.min', { value: workout.durationMinutes })}</span></div>
        <div>{t('workout.rating')} {workout.rating === null ? '—' : `${workout.rating}/5`}</div>
        <div>{t('workout.notes')} {workout.notes ?? '—'}</div>
      </div></div>

      {workout.exercises.map((performed, index) => <PerformedExercise key={index} performed={performed} />)}

      <div className="card mb-3"><div className="card-body">
        <h2 className="h5">{t('workout.summary')}</h2>
        <p className="mb-1">{t('workout.averageRest')} <strong className="metric">{t('unit.sec', { value: workout.averageRestSeconds })}</strong></p>
        {workout.remainingWorkoutsThisWeek !== null && (
          <p className="mb-1">{t('workout.left')} <strong className="metric">{workout.remainingWorkoutsThisWeek}</strong></p>
        )}
        <p className="small text-muted mb-3">{t('workout.statsNote')}</p>
        <ExerciseStats stats={workout.exerciseStats} />
      </div></div>
    </>
  );
}

function PerformedExercise({ performed }: { performed: Performed }) {
  const { t } = useI18n();
  const type = performed.exerciseType;
  const [first, second] = resultColumns[type];
  return (
    <div className="card mb-3"><div className="card-body">
      <h3 className="h6">{performed.exerciseName}</h3>
      <ResponsiveTable label={performed.exerciseName}>
        <thead>
          <tr>
            <th>{t('workout.set')}</th>
            <th>{t('workout.type')}</th>
            <th>{t(first)}</th>
            <th>{t(second)}</th>
            <th>{t('workout.rest')}</th>
          </tr>
        </thead>
        <tbody>
          {performed.sets.map((set) => (
            <tr key={set.setNumber}>
              <td>{set.setNumber}</td>
              <td>{set.setTypeName}</td>
              {resultCells(set, type, t).map((cell, i) => <td key={i} className="metric">{cell}</td>)}
              <td className="metric">{t('unit.sec', { value: set.restSeconds })}</td>
            </tr>
          ))}
        </tbody>
      </ResponsiveTable>
    </div></div>
  );
}

function ExerciseStats({ stats }: { stats: ExerciseStat[] }) {
  const { t } = useI18n();
  return (
    <ResponsiveTable label={t('workout.summary')}>
      <thead>
        <tr>
          <th>{t('common.exercise')}</th>
          <th>{t('workout.sets')}</th>
          <th>{t('workout.heaviest')}</th>
          <th>{t('workout.versusBest')}</th>
          <th>{t('workout.record')}</th>
        </tr>
      </thead>
      <tbody>
        {stats.map((stat) => {
          const record = recordText(stat);
          return (
            <tr key={stat.exerciseName}>
              <td>{stat.exerciseName}</td>
              <td className="metric">{stat.setsCount}</td>
              <td className="metric">{stat.tracksLoad ? t('unit.kg', { value: stat.heaviestLoadKg }) : '—'}</td>
              <td className="metric">{stat.percentOfPreviousBest === null ? '—' : `${formatNumber(stat.percentOfPreviousBest)}%`}</td>
              <td>{record ? t(record) : '—'}</td>
            </tr>
          );
        })}
      </tbody>
    </ResponsiveTable>
  );
}
