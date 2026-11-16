import type { PlainKey } from '../../i18n/i18n';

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
export const MAX_SETS = 200;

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

// A draft with sets wins over one without; otherwise the later change wins, and a tie keeps this device's copy.
export function newerDraft(local: StoredValue | null, server: StoredValue | null): StoredValue | null {
  if (!local || !server) return local ?? server;
  const localHasSets = validSets(local.sets).length > 0;
  if (localHasSets !== validSets(server.sets).length > 0) return localHasSets ? local : server;
  return (Number(server.savedAt) || 0) > (Number(local.savedAt) || 0) ? server : local;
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

export function clockText(seconds: number): string {
  return `${String(Math.floor(seconds / 60)).padStart(2, '0')}:${String(seconds % 60).padStart(2, '0')}`;
}

export function elapsedMinutes(startedAt: number, now: number): number {
  return Math.max(1, Math.ceil(Math.max(0, Math.floor((now - startedAt) / 1000)) / 60));
}

export function finishError(draft: StoredDraft, durationMinutes: number, editing: boolean): PlainKey | null {
  if (editing) return 'draft.editing';
  if (draft.sets.length === 0) return 'draft.noSets';
  if (!Number.isInteger(durationMinutes) || durationMinutes < 1 || durationMinutes > 600) return 'draft.durationMinutes';
  return null;
}
