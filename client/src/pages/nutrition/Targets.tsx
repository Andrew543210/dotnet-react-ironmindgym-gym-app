import { Link } from 'react-router';
import type { NutritionAdvice, Target } from '../../api/types/nutrition';
import { Glyph } from '../../components/ui';
import { formatFixed, formatNumber } from '../../format';
import { useI18n, type PlainKey, type Translate } from '../../i18n/i18n';
import { macros } from './macros';

function targetText(t: Translate, target: Target, unit: PlainKey) {
  return target.source === 'NotSet' ? '—' : `${formatNumber(target.value, 0)} ${t(unit)}`;
}

function sourceHint(t: Translate, target: Target, estimate: PlainKey, carbs: boolean): string {
  if (target.source === 'Personal') return t('nutrition.personal');
  if (target.source === 'NotSet') return t(carbs ? 'nutrition.carbsNotSet' : 'nutrition.notSet');
  return t(estimate);
}

export function Targets({ advice }: { advice: NutritionAdvice }) {
  const { t } = useI18n();
  const estimating = advice.energyEquation !== null;
  const tiles: { label: string; value: string; hint: string }[] = [
    {
      label: t('nutrition.bmr'),
      value: estimating ? `${formatNumber(advice.basalMetabolicRate, 0)} ${t('unit.kcalShort')}` : t('nutrition.off'),
      hint: estimating
        ? t('nutrition.bmrFormula', {
          equation: t(advice.energyEquation === 'Male' ? 'nutrition.male' : 'nutrition.female'),
          constant: advice.energyEquation === 'Male' ? '+ 5' : '− 161',
        })
        : t('nutrition.estimatesOff'),
    },
    {
      label: t('nutrition.activity'),
      value: estimating ? formatFixed(advice.activityMultiplier, 2) : t('nutrition.off'),
      hint: estimating ? t('nutrition.activityHint') : t('nutrition.estimatesOff'),
    },
    ...macros.map((macro) => ({
      label: t(macro.title),
      value: targetText(t, advice[macro.target], macro.unit),
      hint: sourceHint(t, advice[macro.target], macro.estimate, macro.target === 'carbs'),
    })),
  ];

  return (
    <div className="card mt-4"><div className="card-body">
      <div className="section-heading mt-0">
        <h2 className="h5">{t('nutrition.targets')}</h2>
        <Link className="small text-muted" to="/profile/settings">{t('nutrition.editTargets')} <Glyph>↗</Glyph></Link>
      </div>
      <p className="small mb-3">{t('nutrition.priority')}</p>
      <div className="row g-2">
        {tiles.map((tile) => (
          <div className="col-md-4" key={tile.label}>
            <div className="formula-target p-2 h-100">
              <div>{tile.label}: <span className="metric">{tile.value}</span></div>
              <div className="formula-hint">{tile.hint}</div>
            </div>
          </div>
        ))}
      </div>
    </div></div>
  );
}
