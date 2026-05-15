export interface DraftSet {
  exerciseId: number;
  setTypeId: number;
  setTypeName: string;
  weightKg: number;
  reps: number;
  durationSeconds: number;
  intensity: number;
  restSeconds: number;
}

// Form values as typed, so a half-typed number survives a reload.
export interface DraftSettings {
  splitTypeId: string;
  splitDayId: string;
  durationMinutes: string;
  reviewRating: string;
  reviewComment: string;
}

export interface StoredDraft {
  draftId: string;
  sets: DraftSet[];
  timerEnd: number;
  startedAt: number;
  savedAt: number;
  autoDuration: boolean;
  settings: DraftSettings;
}

export type StoredValue = Partial<Omit<StoredDraft, 'settings'>> & { settings?: Partial<Record<keyof DraftSettings, unknown>> };

export const EMPTY_DRAFT_LIFETIME_MS = 2 * 60 * 60 * 1000;

export function validSets(value: unknown): DraftSet[] {
  return Array.isArray(value)
    ? value.filter((set): set is DraftSet => !!set && Number.isInteger(Number((set as DraftSet).exerciseId)))
    : [];
}

export function newDraftId(): string {
  const bytes = crypto.getRandomValues(new Uint8Array(16));
  // Version 4, variant 1; the array always has these bytes.
  bytes[6] = ((bytes[6] ?? 0) & 0x0f) | 0x40;
  bytes[8] = ((bytes[8] ?? 0) & 0x3f) | 0x80;
  const hex = [...bytes].map((b) => b.toString(16).padStart(2, '0')).join('');
  return `${hex.slice(0, 8)}-${hex.slice(8, 12)}-${hex.slice(12, 16)}-${hex.slice(16, 20)}-${hex.slice(20)}`;
}

export function isDraftId(value: unknown): value is string {
  return typeof value === 'string' && /^[0-9a-f-]{36}$/i.test(value);
}

export function freshDraft(defaults: DraftSettings, now = Date.now()): StoredDraft {
  return { draftId: newDraftId(), sets: [], timerEnd: 0, startedAt: now, savedAt: now, autoDuration: true, settings: { ...defaults } };
}

// Settings missing in the stored draft keep the defaults; a start time in the future (a wrong device clock) is ignored.
export function applyStored(stored: StoredValue, base: StoredDraft, now = Date.now()): StoredDraft {
  const startedAt = Number(stored.startedAt);
  const settings = { ...base.settings };
  for (const name of Object.keys(settings) as (keyof DraftSettings)[]) {
    const value = stored.settings?.[name];
    if (typeof value === 'string' || typeof value === 'number') settings[name] = String(value);
  }
  return {
    draftId: isDraftId(stored.draftId) ? stored.draftId : base.draftId,
    sets: validSets(stored.sets),
    timerEnd: Number(stored.timerEnd) || 0,
    startedAt: Number.isFinite(startedAt) && startedAt <= now ? startedAt : base.startedAt,
    savedAt: Number(stored.savedAt) || 0,
    autoDuration: stored.autoDuration !== false,
    settings,
  };
}

export function restoreDraft(stored: StoredValue | null, defaults: DraftSettings, now = Date.now()): StoredDraft {
  const base = freshDraft(defaults, now);
  if (!stored) return base;
  const recentEmpty = now - Number(stored.startedAt) < EMPTY_DRAFT_LIFETIME_MS;
  return validSets(stored.sets).length > 0 || recentEmpty ? applyStored(stored, base, now) : base;
}
