import type { DatedIntake, EarnedAward, WorkoutListItem } from './common';

export interface FriendCard {
  userId: number;
  username: string;
  isFriend: boolean;
  requestSent: boolean;
  requestReceived: boolean;
  averageKcal: number;
  lastFiveWorkouts: WorkoutListItem[];
  lastNutritionLogs: DatedIntake[];
  personalRecords: FriendRecord[];
  achievements: EarnedAward[];
}

export interface FriendRecord {
  exerciseName: string;
  maxWeightKg: number;
  achievedAt: string;
}

export interface FriendIndex {
  friends: FriendCard[];
}

export type FriendRequestResult = 'Sent' | 'AlreadyRequested' | 'Connected' | 'AlreadyConnected';
