import type { Overview, ResearchNote } from '../api/types/dashboard';
import type { CatalogExercise } from '../api/types/exercises';
import type { ProgressEntry } from '../api/types/progress';
import type { WorkoutDetails } from '../api/types/workouts';
import type { DraftSet, DraftSettings } from '../pages/workouts/draft';

export const DRAFT_ID = '0f8fad5b-d9cb-469f-a165-70867728950e';

export const loggedSet: DraftSet = {
  exerciseId: 7, setTypeId: 1, setTypeName: 'Working', weightKg: 60, reps: 5, durationSeconds: 0, intensity: 0, restSeconds: 120,
};

export const draftSettings: DraftSettings = {
  splitTypeId: '2', splitDayId: '3', durationMinutes: '60', reviewRating: '4', reviewComment: '',
};

export const benchPress: CatalogExercise = {
  exerciseId: 7, exerciseName: 'Flat Bench Press', englishName: 'Flat Bench Press', description: '', exerciseType: 'StrengthTraining',
  muscleGroupId: 1, muscleGroupName: 'Chest', muscleSubGroupId: 3, muscleSubGroupName: 'Middle Chest',
};

export const weightedPlank: CatalogExercise = {
  exerciseId: 9, exerciseName: 'Weighted Plank', englishName: 'Weighted Plank', description: '', exerciseType: 'Timed',
  muscleGroupId: 4, muscleGroupName: 'Core', muscleSubGroupId: 6, muscleSubGroupName: 'Abs',
};

export const researchNote: ResearchNote = {
  id: 7, publishedAt: '2021-05-01', title: 'Rest periods', thesisText: 'Longer rest helps strength.', source: 'Journal of Strength',
  sourceUrl: 'https://example.org/rest',
};

export const overview: Overview = {
  username: 'athlete',
  weightKg: 80,
  totalWorkouts: 3,
  todayNutrition: { caloriesKcal: 2100, proteinG: 150, fatG: 60, carbsG: 220 },
  goals: [{ id: 1, title: 'Squat 120 kg', deadline: '2026-12-20', isCompleted: false }],
  recentWorkouts: [{ id: 4, name: 'Legs day', sessionDate: '2026-11-19T17:00:00Z', durationMinutes: 55 }],
  rankName: 'Gym Centurion',
  strengthCoefficient: 3,
  rankPositionPercent: 60,
  rankSteps: [
    { name: 'Noodle Nomad', minStrengthCoefficient: 0, isCurrent: false },
    { name: 'Gym Centurion', minStrengthCoefficient: 3, isCurrent: true },
  ],
  plannedWorkoutsPerWeek: 3,
  completedThisWeek: 2,
  feedItems: [researchNote],
};

export const workout: WorkoutDetails = {
  id: 4,
  name: 'Legs day',
  sessionDate: '2026-11-19T17:00:00Z',
  durationMinutes: 55,
  rating: 4,
  notes: 'Felt strong',
  exercises: [
    {
      exerciseName: 'Barbell Back Squat', exerciseType: 'StrengthTraining',
      sets: [
        { setNumber: 1, setTypeName: 'Warm-up', weightKg: 60, reps: 8, durationSeconds: 0, intensity: 0, restSeconds: 90 },
        { setNumber: 2, setTypeName: 'Working', weightKg: 100, reps: 5, durationSeconds: 0, intensity: 0, restSeconds: 150 },
      ],
    },
    { exerciseName: 'Rowing Machine', exerciseType: 'Cardio', sets: [{ setNumber: 1, setTypeName: 'Working', weightKg: 0, reps: 0, durationSeconds: 600, intensity: 6, restSeconds: 0 }] },
    { exerciseName: 'Weighted Plank', exerciseType: 'Timed', sets: [{ setNumber: 1, setTypeName: 'Working', weightKg: 10, reps: 0, durationSeconds: 60, intensity: 0, restSeconds: 60 }] },
  ],
  averageRestSeconds: 75,
  remainingWorkoutsThisWeek: 1,
  exerciseStats: [
    { exerciseName: 'Barbell Back Squat', setsCount: 2, tracksLoad: true, heaviestLoadKg: 100, percentOfPreviousBest: 105.3, isNewRecord: true },
    { exerciseName: 'Push-Ups', setsCount: 1, tracksLoad: true, heaviestLoadKg: 0, percentOfPreviousBest: null, isNewRecord: false },
    { exerciseName: 'Rowing Machine', setsCount: 1, tracksLoad: false, heaviestLoadKg: 0, percentOfPreviousBest: null, isNewRecord: false },
  ],
  isOwner: true,
  likesCount: 1,
  isLikedByCurrentUser: false,
  comments: [{ authorUsername: 'partner', text: 'Great depth!', createdAt: '2026-11-19T18:00:00Z' }],
};

export function progressEntry(overrides: Partial<ProgressEntry> = {}): ProgressEntry {
  return {
    exerciseId: 7, exerciseName: 'Flat Bench Press', muscleGroup: 'Chest', muscleSubGroup: 'Middle Chest', exerciseType: 'StrengthTraining',
    initialWeightKg: 60, initialReps: 8, initialDurationSeconds: 0, initialIntensity: 0, initialRecordedAt: '2026-10-05T17:00:00Z',
    currentWeightKg: 70, currentReps: 6, currentDurationSeconds: 0, currentIntensity: 0, currentRecordedAt: '2026-11-19T17:00:00Z',
    weightProgressKg: 10, repsProgressCount: -2, cardioDurationProgressSeconds: 0, cardioIntensityProgressCount: 0,
    ...overrides,
  };
}
