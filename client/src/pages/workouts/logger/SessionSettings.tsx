import type { LoggerOptions } from '../../../api/types/workouts';
import { SelectField } from '../../../components/Field';
import { useNow } from '../../../hooks';
import { useI18n } from '../../../i18n/i18n';
import { elapsedMinutes, type DraftSettings, type StoredDraft } from '../draft';
import { dayIds } from './useWorkoutDraft';

interface SessionSettingsProps {
  options: LoggerOptions;
  draft: StoredDraft;
  onChange: (next: StoredDraft) => void;
}

export function SessionSettings({ options, draft, onChange }: SessionSettingsProps) {
  const { t } = useI18n();
  const splitDays = options.splitTypes.find((s) => String(s.id) === draft.settings.splitTypeId)?.days ?? [];
  const dayOptions = splitDays.length > 0
    ? splitDays.map((day) => ({ value: String(day.id), label: day.name }))
    : [{ value: '', label: t('logger.trainingDay') }];

  function setSetting(name: keyof DraftSettings, value: string) {
    const settings = { ...draft.settings, [name]: value };
    if (name === 'splitTypeId') settings.splitDayId = dayIds(options, value)[0];
    onChange({ ...draft, settings, autoDuration: name === 'durationMinutes' ? false : draft.autoDuration });
  }

  function setAutoDuration(on: boolean) {
    const settings = on ? draft.settings : { ...draft.settings, durationMinutes: String(elapsedMinutes(draft.startedAt, Date.now())) };
    onChange({ ...draft, autoDuration: on, settings });
  }

  return (
    <div className="col-12">
      <div className="card">
        <details>
          <summary className="card-header">{t('logger.settings')}{options.activeSplitTypeName ? ` · ${options.activeSplitTypeName}` : ''}</summary>
          <div className="card-body row g-3">
            <SelectField id="splitType" label={t('setup.splitType')} column="col-md-4" value={draft.settings.splitTypeId}
              disabled={options.activeSplitTypeId !== null} onChange={(e) => setSetting('splitTypeId', e.target.value)}>
              {options.splitTypes.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
            </SelectField>
            <SelectField id="splitDay" label={t('logger.splitDay')} column="col-md-4" value={draft.settings.splitDayId}
              onChange={(e) => setSetting('splitDayId', e.target.value)}>
              {dayOptions.map((day) => <option key={day.value} value={day.value}>{day.label}</option>)}
            </SelectField>
            <div className="col-md-4">
              <label htmlFor="durationMinutes" className="form-label">{t('logger.durationMinutes')}</label>
              <DurationInput startedAt={draft.startedAt} auto={draft.autoDuration} value={draft.settings.durationMinutes}
                onChange={(value) => setSetting('durationMinutes', value)} />
              <label className="small mt-2">
                <input type="checkbox" checked={draft.autoDuration} onChange={(e) => setAutoDuration(e.target.checked)} /> {t('logger.useElapsed')}
              </label>
            </div>
          </div>
        </details>
      </div>
    </div>
  );
}

interface DurationInputProps {
  startedAt: number;
  auto: boolean;
  value: string;
  onChange: (value: string) => void;
}

// While it follows the elapsed time, only this field renders again every second.
function DurationInput({ startedAt, auto, value, onChange }: DurationInputProps) {
  const now = useNow(1000);
  return (
    <input id="durationMinutes" type="number" className="form-control" min={1} max={600} inputMode="numeric"
      value={auto ? String(elapsedMinutes(startedAt, now)) : value} onChange={(e) => onChange(e.target.value)} />
  );
}
