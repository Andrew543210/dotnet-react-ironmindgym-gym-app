import type { StoredDraft, StoredValue } from './draft';

export interface DraftStore {
  key: string;
  read(): StoredValue | null;
  write(state: StoredDraft): boolean;
  clear(): void;
  markSent(state: StoredDraft): void;
  forgetIfSent(): boolean;
}

function version(state: StoredValue): string {
  return `${String(state.draftId)}:${Number(state.savedAt) || 0}:${Array.isArray(state.sets) ? state.sets.length : 0}`;
}

export function draftStore(userId: number): DraftStore {
  const key = `ironmind-workout-${userId}`;
  const sentKey = `${key}-sent`;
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
      localStorage.removeItem(sentKey);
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
    markSent(state) {
      try {
        localStorage.setItem(sentKey, version(state));
      } catch {
        /* Without the note the draft is only kept longer. */
      }
    },
    forgetIfSent() {
      const stored = read();
      let sent: string | null;
      try {
        sent = localStorage.getItem(sentKey);
      } catch {
        return false;
      }
      const unsent = stored !== null && Array.isArray(stored.sets) && stored.sets.length > 0 && sent !== version(stored);
      if (unsent) return false;
      clear();
      return true;
    },
  };
}
