import type { ReactNode } from 'react';
import { Link } from 'react-router';
import type { FriendCard } from '../../api/types/friends';
import { Phrase } from '../../components/Phrase';
import { ResponsiveTable } from '../../components/ui';
import { formatNumber, localDateTime, localDay } from '../../format';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';

function Section({ title, empty, children }: { title: string; empty: string | false; children: ReactNode }) {
  return (
    <>
      <hr />
      <h3 className="h6">{title}</h3>
      {empty ? <div className="small text-muted">{empty}</div> : children}
    </>
  );
}

export function FriendDetails({ friend }: { friend: FriendCard }) {
  const { t } = useI18n();
  const { timeZone } = useAthlete();
  return (
    <>
      <Section title={t('friends.lastWorkouts')} empty={friend.lastFiveWorkouts.length === 0 && t('friends.noWorkouts')}>
        <ul className="mb-0 mt-1">
          {friend.lastFiveWorkouts.map((workout) => (
            <li key={workout.id} className="mb-1">
              <Phrase text="workouts.entry" parts={{
                date: <span className="metric">{localDateTime(workout.sessionDate, timeZone).slice(5)}</span>,
                name: workout.name,
                duration: <span className="metric">{t('unit.min', { value: workout.durationMinutes })}</span>,
              }} />
              <Link className="btn btn-outline-light btn-sm ms-2" to={`/friends/${friend.userId}/workouts/${workout.id}`}>{t('common.details')}</Link>
            </li>
          ))}
        </ul>
      </Section>
      <Section title={t('friends.nutrition')} empty={friend.lastNutritionLogs.length === 0 && t('friends.noNutrition')}>
        <ResponsiveTable label={t('friends.nutrition')}>
          <thead>
            <tr>
              <th>{t('common.date')}</th>
              <th>{t('macro.kcal')}</th>
              <th><abbr title={t('macro.protein')}>{t('macro.p')}</abbr></th>
              <th><abbr title={t('macro.fat')}>{t('macro.f')}</abbr></th>
              <th><abbr title={t('macro.carbs')}>{t('macro.c')}</abbr></th>
            </tr>
          </thead>
          <tbody>
            {friend.lastNutritionLogs.map((log) => (
              <tr key={log.date}>
                <td className="metric">{log.date}</td>
                <td className="metric">{formatNumber(log.caloriesKcal)}</td>
                <td className="metric">{formatNumber(log.proteinG)}</td>
                <td className="metric">{formatNumber(log.fatG)}</td>
                <td className="metric">{formatNumber(log.carbsG)}</td>
              </tr>
            ))}
          </tbody>
        </ResponsiveTable>
      </Section>
      <Section title={t('friends.records')} empty={friend.personalRecords.length === 0 && t('friends.noRecords')}>
        <ul className="mb-0 mt-1">
          {friend.personalRecords.map((record) => (
            <li key={record.exerciseName}>
              <Phrase text="friends.record" parts={{
                exercise: record.exerciseName,
                weight: <span className="metric">{t('unit.kg', { value: record.maxWeightKg })}</span>,
                date: <span className="metric">{localDay(record.achievedAt, timeZone)}</span>,
              }} />
            </li>
          ))}
        </ul>
      </Section>
      <Section title={t('friends.awards')} empty={friend.achievements.length === 0 && t('friends.noAwards')}>
        <ul className="mb-0 mt-1">
          {friend.achievements.map((award) => (
            <li key={award.name}>
              <Phrase text="friends.award" parts={{
                name: <strong>{award.name}</strong>,
                condition: <span className="small text-muted">{award.conditionDescription}</span>,
                date: <span className="small text-muted">{localDay(award.achievedAt, timeZone)}</span>,
              }} />
            </li>
          ))}
        </ul>
      </Section>
      <hr />
      <Link to={`/friends/${friend.userId}/progress`} className="btn btn-outline-light btn-sm w-100">{t('friends.viewProgress')}</Link>
    </>
  );
}
