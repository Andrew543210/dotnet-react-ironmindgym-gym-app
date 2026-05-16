import type { CatalogExercise } from '../../../api/types/exercises';
import type { PlainKey, Translate } from '../../../i18n/i18n';
import type { DraftSet } from '../draft';

export interface SetFields {
  setTypeId: string;
  weightKg: string;
  reps: string;
  durationSeconds: string;
  intensity: string;
  restSeconds: string;
}

export function fieldsFrom(set: Partial<Omit<DraftSet, 'setTypeId'>> & { setTypeId?: number | string }, defaultSetTypeId: number): SetFields {
  return {
    setTypeId: String(set.setTypeId ?? defaultSetTypeId),
    weightKg: String(set.weightKg ?? 0),
    reps: String(set.reps || 8),
    durationSeconds: String(set.durationSeconds || 60),
    intensity: String(set.intensity || 5),
    restSeconds: String(set.restSeconds ?? 120),
  };
}

export function startingFields(sets: DraftSet[], exerciseId: number | undefined, defaultSetTypeId: number): SetFields {
  const last = sets.findLast((s) => s.exerciseId === exerciseId);
  return fieldsFrom(last ?? {}, defaultSetTypeId);
}

function numberFrom(text: string): number {
  return text.trim() === '' ? Number.NaN : Number(text);
}

const isWithin = (value: number, min: number, max: number) => value >= min && value <= max;
const isWholeWithin = (value: number, min: number, max: number) => Number.isInteger(value) && isWithin(value, min, max);

function problemWith(set: DraftSet, type: CatalogExercise['exerciseType']): PlainKey | undefined {
  if (type !== 'Cardio' && !isWithin(set.weightKg, 0, 500)) return 'draft.load';
  if (type === 'StrengthTraining' && !isWholeWithin(set.reps, 1, 500)) return 'draft.reps';
  if (type !== 'StrengthTraining' && !isWholeWithin(set.durationSeconds, 1, 86400)) return 'draft.duration';
  if (type === 'Cardio' && !isWholeWithin(set.intensity, 1, 10)) return 'draft.effort';
  return isWholeWithin(set.restSeconds, 0, 3600) ? undefined : 'draft.rest';
}

export function readSet(
  item: CatalogExercise | undefined,
  fields: SetFields,
  setTypeName: string | undefined,
): { set: DraftSet; error?: undefined } | { set?: undefined; error: PlainKey } {
  if (!item || !fields.setTypeId || setTypeName === undefined) return { error: 'draft.chooseFirst' };
  const type = item.exerciseType;
  const set: DraftSet = {
    exerciseId: item.exerciseId,
    setTypeId: Number(fields.setTypeId),
    setTypeName,
    weightKg: type === 'Cardio' ? 0 : numberFrom(fields.weightKg),
    reps: type === 'StrengthTraining' ? numberFrom(fields.reps) : 0,
    durationSeconds: type === 'StrengthTraining' ? 0 : numberFrom(fields.durationSeconds),
    intensity: type === 'Cardio' ? numberFrom(fields.intensity) : 0,
    restSeconds: numberFrom(fields.restSeconds),
  };
  const error = problemWith(set, type);
  return error ? { error } : { set };
}

function resultCells(set: DraftSet, type: CatalogExercise['exerciseType'], t: Translate): [string, string] {
  const load = t('unit.kg', { value: set.weightKg });
  const duration = t('unit.sec', { value: set.durationSeconds });
  switch (type) {
    case 'StrengthTraining': return [load, t('count.reps', { count: set.reps })];
    case 'Cardio': return [duration, t('draft.effortCell', { effort: set.intensity })];
    case 'Timed': return [duration, load];
  }
}

export function setCells(set: DraftSet, item: CatalogExercise | undefined, t: Translate, setTypeName = set.setTypeName): string[] {
  return [
    item?.exerciseName || t('common.exercise'),
    setTypeName,
    ...resultCells(set, item?.exerciseType ?? 'StrengthTraining', t),
    t('unit.sec', { value: set.restSeconds }),
  ];
}
