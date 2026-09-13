import type { ChangeEvent } from 'react';

export const USERNAME_PATTERN = String.raw`[A-Za-z0-9_.\-]{2,50}`;

export const athleteNumbers = ['weightKg', 'heightCm', 'benchPressKg', 'squatKg', 'deadliftKg', 'workoutsPerWeek'] as const;

type TextField<T> = { [K in keyof T]: T[K] extends string ? K : never }[keyof T] & string;

// Answers of number fields as numbers; an empty optional field is null.
export function numbersOf<K extends string>(form: Record<K, string>, names: readonly K[]): Record<K, number> {
  return Object.fromEntries(names.map((name) => [name, Number(form[name])])) as Record<K, number>;
}

export function optionalNumbersOf<K extends string>(form: Record<K, string>, names: readonly K[]): Record<K, number | null> {
  return Object.fromEntries(names.map((name) => [name, form[name] === '' ? null : Number(form[name])])) as Record<K, number | null>;
}

// Each text field gets the id its label points at, its value and a handler that replaces only that field.
export function textFields<T extends object>(form: T, change: (next: T) => void) {
  return (name: TextField<T>) => ({
    id: name,
    value: form[name] as string,
    onChange: (event: ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) =>
      change({ ...form, [name]: event.target.value }),
  });
}
