import type { Intake } from '../../api/types/common';
import type { NutritionAdvice } from '../../api/types/nutrition';
import type { MessageKey } from '../../i18n/i18n';

interface Macro {
  field: keyof Intake;
  target: keyof NutritionAdvice;
  label: MessageKey;
  name: MessageKey;
  title: MessageKey;
  unit: MessageKey;
  max: number;
  estimate: MessageKey;
}

export const macros = [
  { field: 'caloriesKcal', target: 'calories', label: 'field.caloriesKcal', name: 'nutrition.energy', title: 'nutrition.caloriesTarget', unit: 'unit.kcalShort', max: 10000, estimate: 'nutrition.caloriesEstimate' },
  { field: 'proteinG', target: 'protein', label: 'field.proteinG', name: 'macro.protein', title: 'nutrition.proteinTarget', unit: 'unit.gShort', max: 500, estimate: 'nutrition.proteinEstimate' },
  { field: 'fatG', target: 'fat', label: 'field.fatG', name: 'macro.fat', title: 'nutrition.fatTarget', unit: 'unit.gShort', max: 300, estimate: 'nutrition.fatEstimate' },
  { field: 'carbsG', target: 'carbs', label: 'field.carbsG', name: 'macro.carbs', title: 'nutrition.carbsTarget', unit: 'unit.gShort', max: 1000, estimate: 'nutrition.carbsRemainder' },
] as const satisfies readonly Macro[];
