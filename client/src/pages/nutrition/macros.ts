import type { Intake } from '../../api/types/common';
import type { MessageKey } from '../../i18n/i18n';

interface Macro {
  field: keyof Intake;
  label: MessageKey;
  max: number;
}

export const macros = [
  { field: 'caloriesKcal', label: 'field.caloriesKcal', max: 10000 },
  { field: 'proteinG', label: 'field.proteinG', max: 500 },
  { field: 'fatG', label: 'field.fatG', max: 300 },
  { field: 'carbsG', label: 'field.carbsG', max: 1000 },
] as const satisfies readonly Macro[];
