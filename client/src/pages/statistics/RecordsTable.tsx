import type { PersonalRecord } from '../../api/types/statistics';
import { ResponsiveTable } from '../../components/ui';
import { formatNumber, localDay } from '../../format';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';

export function RecordsTable({ records }: { records: PersonalRecord[] }) {
  const { t } = useI18n();
  const athlete = useAthlete();
  return (
    <ResponsiveTable label={t('records.title')} className="table">
      <thead>
        <tr>
          <th>{t('common.exercise')}</th><th>{t('statistics.heaviest')}</th><th>{t('common.date')}</th>
        </tr>
      </thead>
      <tbody>
        {records.map((record) => (
          <tr key={`${record.muscleGroupName}:${record.exerciseName}`}>
            <td>{record.exerciseName}</td>
            <td className="metric">{t('unit.kg', { value: formatNumber(record.maxWeightKg) })}</td>
            <td className="metric">{localDay(record.achievedAt, athlete.timeZone)}</td>
          </tr>
        ))}
      </tbody>
    </ResponsiveTable>
  );
}
