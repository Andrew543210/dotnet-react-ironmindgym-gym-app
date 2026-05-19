import type { NamedOption, WorkoutListItem } from './common';
import type { CatalogExercise } from './exercises';

export interface WorkoutHistory {
  sessions: WorkoutListItem[];
  page: number;
  hasOlderSessions: boolean;
}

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
