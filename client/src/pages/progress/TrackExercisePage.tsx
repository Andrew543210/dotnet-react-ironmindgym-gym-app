import { useState, type SubmitEvent } from 'react';
import { Link, useSearchParams } from 'react-router';
import { api } from '../../api/client';
import type { CatalogExercise } from '../../api/types/exercises';
import type { ResultPair } from '../../api/types/progress';
import { choiceOf, chosenExercise, type ExerciseChoice } from '../../components/exerciseChoice';
import { ExercisePicker } from '../../components/ExercisePicker';
import { ErrorAlert, Glyph, PageState } from '../../components/ui';
import { formatSigned } from '../../format';
import { numbersOf } from '../../forms';
import { useAction, useApi, usePageTitle } from '../../hooks';
import { useI18n, type Text, type Translate } from '../../i18n/i18n';
import { isValid, measures, type Measure } from './measures';
import { ResultColumn } from './ResultColumn';

type ResultTexts = Record<keyof ResultPair, string>;

const initialFields = ['initialValue1', 'initialValue2'] as const;
const currentFields = ['currentValue1', 'currentValue2'] as const;
const resultFields = [...initialFields, ...currentFields] as const;

function useSavedResults(exerciseId: number | undefined) {
  const { data, error, loading, isStale, reload } = useApi<ResultPair | undefined>(
    exerciseId === undefined ? null : `/api/progress/${exerciseId}`);
  if (exerciseId === undefined || (loading && !isStale)) return { retry: reload };
  if (error) return { failed: true, retry: reload };
  const values = Object.fromEntries(resultFields.map((name) => [name, data ? String(data[name]) : ''])) as ResultTexts;
  return { values, retry: reload };
}

export function TrackExercisePage() {
  const { t } = useI18n();
  usePageTitle(t('track.title'));
  const [params] = useSearchParams();
  const { data: catalog, error, loading } = useApi<CatalogExercise[]>('/api/progress/catalog');
  if (!catalog) return <PageState error={error} loading={loading} title={t('track.heading')} />;
  return <TrackExercise catalog={catalog} initialExerciseId={Number(params.get('exerciseId')) || 0} />;
}

function areValid(values: ResultTexts, pair: [Measure, Measure]): boolean {
  return [initialFields, currentFields].every((fields) =>
    isValid(values[fields[0]], pair[0].limits) && isValid(values[fields[1]], pair[1].limits));
}

function comparison(t: Translate, values: ResultTexts, [first, second]: [Measure, Measure]): string {
  const { initialValue1, initialValue2, currentValue1, currentValue2 } = numbersOf(values, resultFields);
  return t('track.compare', {
    first: t(first.change, { value: formatSigned(currentValue1 - initialValue1) }),
    second: t(second.change, { value: formatSigned(currentValue2 - initialValue2) }),
  });
}

function TrackExercise({ catalog, initialExerciseId }: { catalog: CatalogExercise[]; initialExerciseId: number }) {
  const { t, show } = useI18n();
  const [selection, setSelection] = useState(() => choiceOf(catalog.find((e) => e.exerciseId === initialExerciseId)));
  const [edited, setEdited] = useState<{ exerciseId: number; values: ResultTexts }>();
  const [message, setMessage] = useState<{ text: Text; error: boolean }>();
  const save = useAction();

  const exercise = chosenExercise(catalog, selection);
  const saved = useSavedResults(exercise?.exerciseId);
  const values = exercise && edited?.exerciseId === exercise.exerciseId ? edited.values : saved.values;

  function choose(next: ExerciseChoice) {
    setSelection(next);
    setEdited(undefined);
    setMessage(undefined);
  }

  function setValue(name: keyof ResultPair, text: string) {
    if (!exercise || !values) return;
    setEdited({ exerciseId: exercise.exerciseId, values: { ...values, [name]: text } });
  }

  const pair = measures[exercise?.exerciseType ?? 'StrengthTraining'];
  const valid = values !== undefined && areValid(values, pair);

  function progressText(): string {
    if (saved.failed) return t('track.unavailable');
    if (!values) return t('track.loading');
    return valid ? comparison(t, values, pair) : t('track.enter');
  }

  function submit(event: SubmitEvent) {
    event.preventDefault();
    if (!exercise || !values) return;
    if (!valid) {
      setMessage({ text: { key: 'track.invalid' }, error: true });
      return;
    }
    void save.run(async () => {
      setMessage(undefined);
      await api.put(`/api/progress/${exercise.exerciseId}`, numbersOf(values, resultFields));
      setMessage({ text: { key: 'track.saved' }, error: false });
    });
  }

  const column = { measures: pair, values, disabled: !values || save.busy, onChange: setValue };

  return (
    <>
      <h1 className="h2">{t('track.heading')}</h1>
      <p className="small text-muted">{t('progress.note')}</p>
      <div className="mb-4"><Link to="/progress" className="btn btn-outline-light btn-sm"><Glyph>←</Glyph> {t('track.back')}</Link></div>

      <div className="card mb-4">
        <div className="card-header">{t('track.select')}</div>
        <div className="card-body"><div className="row g-3">
          <ExercisePicker catalog={catalog} choice={selection} onChoose={choose} disabled={save.busy} />
        </div></div>
      </div>

      {exercise && (
        <form className="row g-3" onSubmit={submit} noValidate>
          <ResultColumn {...column} title={t('track.initial')} fields={initialFields} />
          <div className="col-md-4">
            <div className="card">
              <div className="card-header"><h2 className="h6 mb-0 text-uppercase">{t('track.progress')}</h2></div>
              <div className="card-body text-center" role="status">{progressText()}</div>
            </div>
          </div>
          <ResultColumn {...column} title={t('track.current')} fields={currentFields}>
            <button type="submit" className="btn btn-primary w-100" disabled={column.disabled}>{t('track.setResult')}</button>
          </ResultColumn>
        </form>
      )}

      {saved.failed && (
        <div className="alert alert-danger mt-4" role="alert">
          {t('track.loadFailed')}
          <button type="button" className="btn btn-outline-secondary btn-sm ms-2" onClick={saved.retry}>{t('common.retry')}</button>
        </div>
      )}
      <div className="mt-4"><ErrorAlert error={save.error} /></div>
      {message && <div className={`alert mt-4 ${message.error ? 'alert-danger' : 'alert-success'}`} role="status">{show(message.text)}</div>}
    </>
  );
}
