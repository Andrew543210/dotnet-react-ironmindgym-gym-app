import type { NutritionDay } from '../../api/types/nutrition';
import { ResponsiveTable } from '../../components/ui';
import { formatNumber } from '../../format';
import { useI18n } from '../../i18n/i18n';

export function RecentEntries({ day, onChoose }: { day: NutritionDay; onChoose: (date: string) => void }) {
  const { t } = useI18n();
  return (
    <div className="card mt-4"><div className="card-body">
      <h2 className="h5">{t('nutrition.recent')}</h2>
      {day.recentLogs.length === 0 ? <p className="mb-0">{t('nutrition.none')}</p> : (
        <ResponsiveTable label={t('nutrition.recent')} className="table table-sm mt-3 mb-0">
          <thead>
            <tr>
              <th>{t('common.date')}</th><th>{t('macro.kcal')}</th><th>{t('macro.p')}</th><th>{t('macro.f')}</th><th>{t('macro.c')}</th>
              <th><span className="visually-hidden">{t('common.edit')}</span></th>
            </tr>
          </thead>
          <tbody>
            {day.recentLogs.map((log) => (
              <tr key={log.date}>
                <td className="metric">{log.date}</td>
                <td className="metric">{formatNumber(log.caloriesKcal, 0)}</td>
                <td className="metric">{formatNumber(log.proteinG)}</td>
                <td className="metric">{formatNumber(log.fatG)}</td>
                <td className="metric">{formatNumber(log.carbsG)}</td>
                <td className="text-end">
                  {log.date === day.date
                    ? <span className="badge text-bg-light">{t('nutrition.selected')}</span>
                    : <button type="button" className="btn btn-outline-light btn-sm" onClick={() => onChoose(log.date)}>{t('common.edit')}</button>}
                </td>
              </tr>
            ))}
          </tbody>
        </ResponsiveTable>
      )}
    </div></div>
  );
}
