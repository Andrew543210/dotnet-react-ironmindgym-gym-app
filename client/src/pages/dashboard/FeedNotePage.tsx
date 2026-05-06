import { Link, useParams } from 'react-router';
import type { ResearchNote } from '../../api/types/dashboard';
import { PageState } from '../../components/ui';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';

export function FeedNotePage() {
  const { t } = useI18n();
  usePageTitle(t('feed.title'));
  const { id } = useParams();
  const { data, error, loading } = useApi<ResearchNote>(`/api/feed/${Number(id)}`);
  // A change of language reloads the note; the one on screen stays until the translation comes.
  if (!data) return <PageState error={error} loading={loading} title={t('feed.title')} />;
  return (
    <>
      <h1 className="h2">{t('feed.title')}</h1>
      <div className="card"><div className="card-body">
        <div className="small text-muted mb-2">{t('feed.year', { year: data.publishedAt.slice(0, 4) })}</div>
        <h2 className="h4 mb-3">{data.title}</h2>
        <p>{data.thesisText}</p>
        <p className="mb-3"><strong>{t('feed.source')}</strong> {data.source}</p>
        {data.sourceUrl && <a href={data.sourceUrl} target="_blank" rel="noopener noreferrer" className="btn btn-light">{t('feed.read')}</a>}
      </div></div>
      <div className="mt-3"><Link to="/" className="btn btn-outline-light">{t('feed.back')}</Link></div>
    </>
  );
}
