import type { PersonalRecord } from '../../api/types/statistics';
import { ResponsiveTable } from '../../components/ui';
import { formatNumber, localDay } from '../../format';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';

export function RecordsTable({ records, grouped }: { records: PersonalRecord[]; grouped: boolean }) {
  const { t } = useI18n();
  const athlete = useAthlete();
  return (
    <ResponsiveTable label={t('records.title')} className={grouped ? 'table table-striped table-sm' : 'table'}>
      <thead>
        <tr>
          {grouped && <><th>{t('records.group')}</th><th>{t('records.focus')}</th></>}
          <th>{t('common.exercise')}</th><th>{t('statistics.heaviest')}</th><th>{t('common.date')}</th>
        </tr>
      </thead>
      <tbody>
        {records.map((record) => (
          <tr key={`${record.muscleGroupName}:${record.exerciseName}`}>
            {grouped && <><td>{record.muscleGroupName}</td><td>{record.muscleSubGroupName}</td></>}
            <td>{record.exerciseName}</td>
            <td className="metric">{t('unit.kg', { value: formatNumber(record.maxWeightKg) })}</td>
            <td className="metric">{localDay(record.achievedAt, athlete.timeZone)}</td>
          </tr>
        ))}
      </tbody>
    </ResponsiveTable>
  );
}
