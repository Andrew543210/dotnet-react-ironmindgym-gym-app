import type { ExerciseType } from '../../api/types/common';
import type { MessageKey, PlainKey } from '../../i18n/i18n';

interface Limits {
  min: number;
  max: number;
  step: number;
}

// How one of the two values of a result is named, bounded and compared.
export interface Measure {
  label: PlainKey;
  placeholder?: PlainKey;
  change: Extract<MessageKey, 'track.kgLoad' | 'track.repsUnit' | 'track.secDuration' | 'track.effortPoints'>;
  limits: Limits;
}

const load = { min: 0, max: 500, step: 0.5 };

const duration: Measure = {
  label: 'track.durationSeconds', placeholder: 'track.secondsPlaceholder',
  change: 'track.secDuration', limits: { min: 1, max: 86400, step: 1 },
};

export const measures: Record<ExerciseType, [Measure, Measure]> = {
  StrengthTraining: [
    {
      label: 'track.load', placeholder: 'unit.kgShort',
      change: 'track.kgLoad', limits: load,
    },
    {
      label: 'track.reps', placeholder: 'track.reps',
      change: 'track.repsUnit', limits: { min: 1, max: 500, step: 1 },
    },
  ],
  Cardio: [
    duration,
    {
      label: 'track.intensity',
      change: 'track.effortPoints', limits: { min: 1, max: 10, step: 1 },
    },
  ],
  Timed: [
    duration,
    {
      label: 'track.externalLoad', placeholder: 'unit.kgShort',
      change: 'track.kgLoad', limits: load,
    },
  ],
};

export function isValid(text: string, { min, max, step }: Limits): boolean {
  const value = Number(text);
  const steps = (value - min) / step;
  // The tolerance absorbs the rounding of decimal steps.
  return text.trim() !== '' && value >= min && value <= max && Math.abs(steps - Math.round(steps)) < 1e-6;
}
