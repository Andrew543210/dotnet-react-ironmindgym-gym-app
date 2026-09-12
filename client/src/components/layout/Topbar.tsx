import { Link } from 'react-router';
import { useI18n } from '../../i18n/i18n';
import { LanguageSwitch } from '../LanguageSwitch';
import { Glyph } from '../ui';

interface TopbarProps {
  signedIn: boolean;
  signingOut: boolean;
  onSignOut: () => void;
}

export function Topbar({ signedIn, signingOut, onSignOut }: TopbarProps) {
  const { t } = useI18n();
  return (
    <header className="topbar">
      {signedIn
        ? <div><span className="status-dot"></span><span className="topbar-label">{t('topbar.journal')}</span></div>
        : <Link className="brand" to="/login">IronMind</Link>}
      <div className="d-flex align-items-center gap-3">
        <LanguageSwitch />
        {signedIn ? (
          <>
            <Link className="profile-link" to="/profile">{t('nav.account')} <Glyph>↗</Glyph></Link>
            <button type="button" className="btn btn-sm btn-outline-secondary" disabled={signingOut} onClick={onSignOut}>{t('nav.signOut')}</button>
          </>
        ) : <span className="text-muted small topbar-motto">{t('topbar.public')}</span>}
      </div>
    </header>
  );
}
