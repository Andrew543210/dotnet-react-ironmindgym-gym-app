import type { NamedOption } from './common';
import type { CatalogExercise } from './exercises';

export interface LoggerOptions {
  activeSplitTypeName: string | null;
  activeSplitTypeId: number | null;
  splitTypes: (NamedOption & { days: NamedOption[] })[];
  setTypes: NamedOption[];
  defaultSetTypeId: number;
  exercises: CatalogExercise[];
}

export interface PreviousSet {
  weightKg: number;
  reps: number;
  durationSeconds: number;
  intensity: number;
  restSeconds: number;
  setTypeId: number;
  localDate: string;
}
