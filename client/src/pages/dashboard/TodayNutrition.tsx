import type { Intake } from '../../api/types/common';
import { formatNumber } from '../../format';
import { useI18n } from '../../i18n/i18n';

const whole = (value: number | undefined) => (value === undefined ? '—' : formatNumber(value, 0));

export function TodayNutrition({ intake }: { intake: Intake | null }) {
  const { t } = useI18n();
  const macros = [
    { label: t('macro.protein'), grams: intake?.proteinG },
    { label: t('macro.carbs'), grams: intake?.carbsG },
    { label: t('macro.fat'), grams: intake?.fatG },
  ];
  return (
    <div className="card"><div className="card-body">
      <p className="stat-label">{t('dashboard.energy')}</p>
      <div className="stat-value">{whole(intake?.caloriesKcal)} <small>{t('unit.kcalShort')}</small></div>
      <div className="macro-grid mt-4">
        {macros.map((macro) => (
          <div key={macro.label}><span>{whole(macro.grams)}<small> {t('unit.gShort')}</small></span><p>{macro.label}</p></div>
        ))}
      </div>
    </div></div>
  );
}
