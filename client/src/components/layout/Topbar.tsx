import { Link } from 'react-router';
import { useI18n } from '../../i18n/i18n';

export function Topbar({ signedIn }: { signedIn: boolean }) {
  const { t } = useI18n();
  return (
    <header className="topbar">
      {signedIn
        ? <div><span className="status-dot"></span><span className="topbar-label">{t('topbar.journal')}</span></div>
        : <Link className="brand" to="/login">IronMind</Link>}
      <div className="d-flex align-items-center gap-3">
        {!signedIn && <span className="text-muted small topbar-motto">{t('topbar.public')}</span>}
      </div>
    </header>
  );
}
