import { describe, expect, it } from 'vitest';
import { draftSettings, loggedSet } from '../../test/fixtures';
import {
  EMPTY_DRAFT_LIFETIME_MS, applyStored, freshDraft, isDraftId, newDraftId,
  restoreDraft, validSets, type DraftSet
} from './draft';
import { draftStore } from './draftStore';

const set = (overrides: Partial<DraftSet> = {}): DraftSet => ({ ...loggedSet, ...overrides });

describe('draft store', () => {
  it('keeps one draft per athlete in local storage', () => {
    const store = draftStore(5);

    store.write({ ...freshDraft(draftSettings), sets: [set()] });

    expect(store.key).toBe('ironmind-workout-5');
    expect(store.read()?.sets).toEqual([set()]);
    expect(draftStore(6).read()).toBeNull();
    store.clear();
    expect(store.read()).toBeNull();
  });

  it('treats damaged storage as no draft', () => {
    localStorage.setItem('ironmind-workout-5', '{not json');
    expect(draftStore(5).read()).toBeNull();
    expect(validSets([null, { exerciseId: 'x' }, set()])).toEqual([set()]);
    expect(validSets('nope')).toEqual([]);
  });
});

describe('restoring a draft', () => {
  const now = Date.UTC(2026, 10, 20, 18, 0);

  it('continues stored sets with the stored settings, even without a split id', () => {
    const stored = {
      draftId: '0f8fad5b-d9cb-469f-a165-70867728950e', sets: [set()], timerEnd: now + 30_000, startedAt: now - 600_000,
      autoDuration: false, settings: { splitDayId: '4', durationMinutes: '45', reviewRating: '5', reviewComment: 'Heavy' },
    };

    const draft = restoreDraft(stored, draftSettings, now);

    expect(draft.draftId).toBe(stored.draftId);
    expect(draft.sets).toHaveLength(1);
    expect(draft.timerEnd).toBe(now + 30_000);
    expect(draft.autoDuration).toBe(false);
    expect(draft.settings).toEqual({ splitTypeId: '2', splitDayId: '4', durationMinutes: '45', reviewRating: '5', reviewComment: 'Heavy' });
  });

  it('keeps the clock of an empty draft for two hours, then starts fresh', () => {
    const recent = restoreDraft({ startedAt: now - 60_000, sets: [] }, draftSettings, now);
    const old = restoreDraft({ startedAt: now - EMPTY_DRAFT_LIFETIME_MS - 1, sets: [] }, draftSettings, now);

    expect(recent.startedAt).toBe(now - 60_000);
    expect(old.startedAt).toBe(now);
    expect(isDraftId(old.draftId)).toBe(true);
  });

  it('ignores a start time in the future and a broken draft id', () => {
    const base = freshDraft(draftSettings, now);
    const draft = applyStored({ startedAt: now + 5000, draftId: 'abc', sets: [set()] }, base, now);

    expect(draft.startedAt).toBe(now);
    expect(draft.draftId).toBe(base.draftId);
  });

  it('keeps settings that are text or numbers and drops anything else', () => {
    const base = freshDraft(draftSettings, now);
    const draft = applyStored({ settings: { durationMinutes: 45, reviewComment: { text: 'hacked' }, reviewRating: '5' } }, base, now);

    expect(draft.settings).toEqual({ ...draftSettings, durationMinutes: '45', reviewRating: '5' });
  });

  it('creates version 4 ids', () => {
    expect(newDraftId()).toMatch(/^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/);
  });
});
