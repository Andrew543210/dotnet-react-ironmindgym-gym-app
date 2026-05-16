export interface NamedOption {
  id: number;
  name: string;
}

export type ExerciseType = 'StrengthTraining' | 'Cardio' | 'Timed';

export interface Intake {
  caloriesKcal: number;
  proteinG: number;
  fatG: number;
  carbsG: number;
}

export interface WorkoutListItem {
  id: number;
  name: string;
  sessionDate: string;
  durationMinutes: number;
}
