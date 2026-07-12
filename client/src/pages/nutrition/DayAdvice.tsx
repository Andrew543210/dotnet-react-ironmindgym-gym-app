import type { NutritionDay } from '../../api/types/nutrition';
import { formatNumber } from '../../format';
import { useI18n, type Translate } from '../../i18n/i18n';
import { macros } from './macros';

function tips(t: Translate, day: NutritionDay): string[] {
  const { advice } = day;
  const result: string[] = [];
  if (advice.targetsSet === 0) result.push(t('nutrition.setTargets'));
  if (advice.targetsExceedEnergy) result.push(t('nutrition.exceeds'));
  for (const macro of macros) {
    const target = advice[macro.target];
    if (target.value > 0)
      result.push(t('nutrition.line', { name: t(macro.name), logged: formatNumber(day[macro.field], 0), target: formatNumber(target.value, 0) }));
  }
  if (advice.macrosDisagreeWithEnergy) result.push(t('nutrition.macroEnergy', { kcal: formatNumber(advice.macroEnergyKcal, 0) }));
  if (advice.weekDaysLogged > 0)
    result.push(t('nutrition.weekAverage', { count: advice.weekDaysLogged, kcal: formatNumber(advice.weekAverageKcal, 0) }));
  return result;
}

export function DayAdvice({ day }: { day: NutritionDay }) {
  const { t } = useI18n();
  const { advice } = day;
  return (
    <div className="alert alert-info mt-4">
      <div><strong>{t('nutrition.comparison')}:</strong> {t('nutrition.summary')}</div>
      <div className="mt-1">
        <span>
          {advice.targetsSet === 0
            ? t('nutrition.noTargets')
            : t('nutrition.matched', { matched: advice.targetsMatched, total: advice.targetsSet })}
        </span>
        {' · '}<span className="metric">{t('nutrition.score', { score: advice.score })}</span>
      </div>
      <hr />
      <ul className="mb-0">{tips(t, day).map((tip) => <li key={tip}>{tip}</li>)}</ul>
    </div>
  );
}
