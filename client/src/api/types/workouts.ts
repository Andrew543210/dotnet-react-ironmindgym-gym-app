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
