import type { Overview, ResearchNote } from '../api/types/dashboard';
import type { CatalogExercise } from '../api/types/exercises';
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
