import type { ExerciseType } from '../../api/types/common';
import type { MessageKey, PlainKey } from '../../i18n/i18n';

interface Limits {
  min: number;
  max: number;
  step: number;
}

// How one of the two values of a result is named, bounded and compared.
export interface Measure {
  field: 'weightKg' | 'reps' | 'durationSeconds' | 'intensity';
  label: PlainKey;
  placeholder?: PlainKey;
  newLabel: PlainKey;
  newPlaceholder: PlainKey;
  change: Extract<MessageKey, 'track.kgLoad' | 'track.repsUnit' | 'track.secDuration' | 'track.effortPoints'>;
  limits: Limits;
}

const load = { min: 0, max: 500, step: 0.5 };

const duration: Measure = {
  field: 'durationSeconds', label: 'track.durationSeconds', placeholder: 'track.secondsPlaceholder',
  newLabel: 'progress.secondsLabel', newPlaceholder: 'progress.seconds', change: 'track.secDuration', limits: { min: 1, max: 86400, step: 1 },
};

export const measures: Record<ExerciseType, [Measure, Measure]> = {
  StrengthTraining: [
    {
      field: 'weightKg', label: 'track.load', placeholder: 'unit.kgShort',
      newLabel: 'progress.newWeightLabel', newPlaceholder: 'progress.newWeight', change: 'track.kgLoad', limits: load,
    },
    {
      field: 'reps', label: 'track.reps', placeholder: 'track.reps',
      newLabel: 'progress.newRepsLabel', newPlaceholder: 'progress.newReps', change: 'track.repsUnit', limits: { min: 1, max: 500, step: 1 },
    },
  ],
  Cardio: [
    duration,
    {
      field: 'intensity', label: 'track.intensity',
      newLabel: 'progress.effortLabel', newPlaceholder: 'progress.effortLabel', change: 'track.effortPoints', limits: { min: 1, max: 10, step: 1 },
    },
  ],
  Timed: [
    duration,
    {
      field: 'weightKg', label: 'track.externalLoad', placeholder: 'unit.kgShort',
      newLabel: 'progress.loadLabel', newPlaceholder: 'progress.loadShort', change: 'track.kgLoad', limits: load,
    },
  ],
};

export function isValid(text: string, { min, max, step }: Limits): boolean {
  const value = Number(text);
  const steps = (value - min) / step;
  // The tolerance absorbs the rounding of decimal steps.
  return text.trim() !== '' && value >= min && value <= max && Math.abs(steps - Math.round(steps)) < 1e-6;
}
