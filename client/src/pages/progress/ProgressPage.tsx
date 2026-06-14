import { Link } from 'react-router';
import { api } from '../../api/client';
import type { ProgressEntry } from '../../api/types/progress';
import { ErrorAlert, Glyph, PageState } from '../../components/ui';
import { useFlashHere } from '../../flash';
import { useAction, useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { ProgressGroups } from './ProgressCards';
import { QuickUpdate } from './QuickUpdate';

export function ProgressPage() {
  const { t } = useI18n();
  usePageTitle(t('progress.title'));
  const flashHere = useFlashHere();
  const { data, error, loading, reload } = useApi<ProgressEntry[]>('/api/progress');
  const remove = useAction();

  function deleteEntry(entry: ProgressEntry) {
    if (!window.confirm(t('progress.confirmDelete', { name: entry.exerciseName }))) return;
    void remove.run(async () => {
      await api.delete(`/api/progress/${entry.exerciseId}`);
      flashHere({ key: 'progress.deleted' });
      reload();
    });
  }

  return (
    <div className="mt-4">
      <h1 className="h2 mb-4">{t('progress.heading')}</h1>
      <p className="small text-muted">{t('progress.note')}</p>
      <div className="mb-4"><Link to="/progress/track" className="btn btn-primary"><Glyph>+</Glyph> {t('progress.add')}</Link></div>
      <ErrorAlert error={remove.error} />
      {!data && <PageState error={error} loading={loading} />}
      {data?.length === 0 && <div className="alert alert-info">{t('progress.empty')}</div>}
      {data && data.length > 0 && (
        <ProgressGroups entries={data} renderControls={(entry) => (
          <>
            <QuickUpdate entry={entry} onSaved={reload} />
            <div className="row g-2 mt-auto">
              <div className="col-6">
                <Link className="btn btn-sm btn-outline-primary w-100" to={`/progress/track?exerciseId=${entry.exerciseId}`}>{t('common.edit')}</Link>
              </div>
              <div className="col-6">
                <button type="button" className="btn btn-sm btn-outline-danger w-100" disabled={remove.busy} onClick={() => deleteEntry(entry)}>
                  {t('common.delete')}
                </button>
              </div>
            </div>
          </>
        )} />
      )}
    </div>
  );
}
