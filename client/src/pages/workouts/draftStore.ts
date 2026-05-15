import type { StoredDraft, StoredValue } from './draft';

export interface DraftStore {
  key: string;
  read(): StoredValue | null;
  write(state: StoredDraft): boolean;
  clear(): void;
}

export function draftStore(userId: number): DraftStore {
  const key = `ironmind-workout-${userId}`;
  function read(): StoredValue | null {
    try {
      const raw = localStorage.getItem(key);
      const value: unknown = raw ? JSON.parse(raw) : null;
      return value && typeof value === 'object' ? value : null;
    } catch {
      return null;
    }
  }
  function clear() {
    try {
      localStorage.removeItem(key);
    } catch {
      /* Storage may be unavailable. */
    }
  }
  return {
    key,
    read,
    write(state) {
      try {
        const raw = JSON.stringify(state);
        // Writing the same text again would only wake other tabs for nothing.
        if (localStorage.getItem(key) !== raw) localStorage.setItem(key, raw);
        return true;
      } catch {
        return false;
      }
    },
    clear,
  };
}
