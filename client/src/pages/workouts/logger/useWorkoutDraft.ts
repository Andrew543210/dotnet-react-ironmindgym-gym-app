import { useEffect, useMemo, useRef, useState } from 'react';
import type { LoggerOptions } from '../../../api/types/workouts';
import type { Text } from '../../../i18n/i18n';
import { applyStored, freshDraft, restoreDraft, type DraftSettings, type StoredDraft } from '../draft';
import { draftStore } from '../draftStore';

const draftSaved: Text = { key: 'logger.draftSaved' };

// A split without days logs a general training day, kept as an empty id.
export function dayIds(options: LoggerOptions, splitTypeId: string): [string, ...string[]] {
  const [first, ...rest] = (options.splitTypes.find((s) => String(s.id) === splitTypeId)?.days ?? []).map((day) => String(day.id));
  return first === undefined ? [''] : [first, ...rest];
}

function withValidSplit(draft: StoredDraft, options: LoggerOptions): StoredDraft {
  const split = options.splitTypes.find((s) => String(s.id) === draft.settings.splitTypeId) ?? options.splitTypes[0];
  const splitTypeId = split ? String(split.id) : '';
  const days = dayIds(options, splitTypeId);
  const day = days.includes(draft.settings.splitDayId) ? draft.settings.splitDayId : days[0];
  return { ...draft, settings: { ...draft.settings, splitTypeId, splitDayId: day } };
}

function storageWorks(): boolean {
  try {
    localStorage.setItem('ironmind-storage-check', '1');
    localStorage.removeItem('ironmind-storage-check');
    return true;
  } catch {
    return false;
  }
}

function emptied(draft: StoredDraft): StoredDraft {
  return { ...freshDraft(draft.settings), autoDuration: draft.autoDuration };
}

interface WorkoutDraftOptions {
  options: LoggerOptions;
  userId: number;
  onReplaced: () => void;
}

// Restored from this device, saved on it after every change, followed across tabs and guarded against closing the page.
export function useWorkoutDraft({ options, userId, onReplaced }: WorkoutDraftOptions) {
  const store = useMemo(() => draftStore(userId), [userId]);
  const defaults = useMemo<DraftSettings>(() => {
    const splitTypeId = String(options.activeSplitTypeId ?? options.splitTypes[0]?.id ?? '');
    return { splitTypeId, splitDayId: dayIds(options, splitTypeId)[0], durationMinutes: '60', reviewRating: '4', reviewComment: '' };
  }, [options]);

  const [draft, setDraft] = useState(() => withValidSplit(restoreDraft(store.read(), defaults), options));
  const [status, setStatus] = useState<Text>(() => (draft.sets.length
    ? { key: 'logger.restored', params: { count: draft.sets.length } }
    : draftSaved));
  const [canStore] = useState(storageWorks);

  const saved = useRef(false);
  const changedElsewhere = useRef(false);
  const replaced = useRef(onReplaced);

  function update(next: StoredDraft, message = draftSaved) {
    setDraft({ ...next, savedAt: Date.now() });
    setStatus(message);
  }

  useEffect(() => {
    if (saved.current) return;
    if (changedElsewhere.current) {
      changedElsewhere.current = false;
      return;
    }
    store.write(draft);
  }, [draft, store]);

  useEffect(() => {
    replaced.current = onReplaced;
  });

  useEffect(() => {
    function onStorage(event: StorageEvent) {
      if (event.key !== store.key) return;
      const stored = store.read();
      changedElsewhere.current = true;
      replaced.current();
      setDraft((current) => (stored ? withValidSplit(applyStored(stored, current), options) : emptied(current)));
      setStatus({ key: 'logger.updatedElsewhere' });
    }
    window.addEventListener('storage', onStorage);
    return () => window.removeEventListener('storage', onStorage);
  }, [store, options]);

  useEffect(() => {
    if (draft.sets.length === 0) return;
    function onBeforeUnload(event: BeforeUnloadEvent) {
      if (!saved.current) event.preventDefault();
    }
    window.addEventListener('beforeunload', onBeforeUnload);
    return () => window.removeEventListener('beforeunload', onBeforeUnload);
  }, [draft.sets.length]);

  function discard() {
    store.clear();
    update(emptied(draft), { key: 'logger.newWorkout' });
  }

  // A failure keeps the draft.
  async function submit<T>(send: () => Promise<T>): Promise<T> {
    const result = await send();
    saved.current = true;
    store.clear();
    return result;
  }

  return { draft, status, canStore, update, discard, submit };
}
