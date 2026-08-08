import { Link } from 'react-router';
import type { PersonalRecord } from '../../api/types/statistics';
import { Glyph, PageState } from '../../components/ui';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { RecordsTable } from './RecordsTable';

export function RecordsPage() {
  const { t } = useI18n();
  usePageTitle(t('records.title'));
  const { data, error, loading } = useApi<PersonalRecord[]>('/api/statistics/records');
  return (
    <>
      <h1 className="h2">{t('records.title')}</h1>
      <p className="small text-muted">{t('records.note')}</p>
      {!data && <PageState error={error} loading={loading} />}
      {data?.length === 0 && <p className="text-muted">{t('statistics.noRecords')}</p>}
      {data && data.length > 0 && <RecordsTable records={data} grouped />}
      <Link to="/statistics" className="btn btn-outline-secondary mt-3"><Glyph>←</Glyph> {t('records.back')}</Link>
    </>
  );
}
