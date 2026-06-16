import type { ExerciseType } from './common';

export interface ProgressEntry {
  exerciseId: number;
  exerciseName: string;
  muscleGroup: string;
  muscleSubGroup: string;
  exerciseType: ExerciseType;
  initialWeightKg: number;
  initialReps: number;
  initialDurationSeconds: number;
  initialIntensity: number;
  initialRecordedAt: string;
  currentWeightKg: number;
  currentReps: number;
  currentDurationSeconds: number;
  currentIntensity: number;
  currentRecordedAt: string;
  weightProgressKg: number;
  repsProgressCount: number;
  cardioDurationProgressSeconds: number;
  cardioIntensityProgressCount: number;
}

export interface ResultPair {
  initialValue1: number;
  initialValue2: number;
  currentValue1: number;
  currentValue2: number;
}

export interface FriendProgress {
  friendUsername: string;
  currentStrengthCoefficient: number;
  exercises: ProgressEntry[];
}
