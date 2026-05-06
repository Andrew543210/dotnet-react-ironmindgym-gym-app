import { Link } from 'react-router';
import type { ResearchNote } from '../../api/types/dashboard';
import { Glyph } from '../../components/ui';
import { useI18n } from '../../i18n/i18n';

export function ResearchNotes({ notes }: { notes: ResearchNote[] }) {
  const { t } = useI18n();
  return (
    <div className="feed-grid">
      {notes.map((note) => (
        <article className="feed-card" key={note.id}>
          <span className="eyebrow">{t('dashboard.trainingNotes')}</span>
          <h3 className="h5">{note.title}</h3>
          <p>{note.thesisText}</p>
          <div className="source-label mb-3">{note.source}</div>
          <div className="d-flex flex-wrap gap-2">
            {note.sourceUrl && <a className="btn btn-outline-secondary btn-sm" href={note.sourceUrl} target="_blank" rel="noopener noreferrer">{t('dashboard.readSource')} <Glyph>↗</Glyph></a>}
            <Link className="btn btn-outline-secondary btn-sm" to={`/feed/${note.id}`}>{t('dashboard.viewNote')}</Link>
          </div>
        </article>
      ))}
    </div>
  );
}
