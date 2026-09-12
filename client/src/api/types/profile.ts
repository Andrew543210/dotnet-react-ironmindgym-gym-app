import type { EarnedAward, NamedOption } from './common';

export interface Profile {
  username: string;
  email: string;
  age: number;
  rankName: string;
  strengthCoefficient: number;
  weightKg: number | null;
  heightCm: number | null;
  weighedOn: string | null;
  benchPressKg: number | null;
  squatKg: number | null;
  deadliftKg: number | null;
  weightHistory: { date: string; valueKg: number }[];
  achievements: EarnedAward[];
}

export interface SetupForm {
  splitTypes: NamedOption[];
  alreadyCompleted: boolean;
}
