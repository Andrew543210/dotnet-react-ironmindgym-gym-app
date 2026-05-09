import { Outlet } from 'react-router';
import { errorMessages } from '../api/client';
import { useI18n } from '../i18n/i18n';
import { useSession } from '../session';
import { MobileNav } from './layout/MobileNav';
import { Sidebar } from './layout/Sidebar';
import { Topbar } from './layout/Topbar';
import { useFlash } from './layout/useFlash';
import { useFocusAfterNavigation } from './layout/useFocusAfterNavigation';
import { useSignOut } from './layout/useSignOut';

export function Layout() {
  const { session } = useSession();
  const { t, show } = useI18n();
  const flash = useFlash();
  const main = useFocusAfterNavigation();
  const signOut = useSignOut();
  const signedIn = session !== null;

  return (
    <div className={signedIn ? undefined : 'public-shell'}>
      <a href="#main" className="skip-link">{t('nav.skip')}</a>
      {signedIn && <Sidebar />}
      <div className="page-shell">
        <Topbar signedIn={signedIn} signingOut={signOut.busy} onSignOut={signOut.start} />
        <main id="main" ref={main} tabIndex={-1} className="main-content">
          {flash.message && <div className="alert alert-success" role="status">{show(flash.message)}</div>}
          {signedIn && signOut.error !== undefined && (
            <div className="alert alert-danger" role="alert">{t('nav.signOutFailed')} {errorMessages(signOut.error).join(' ')}</div>
          )}
          <Outlet />
        </main>
        <footer className="page-footer"><span>IronMind</span><span>{t('footer.motto')}</span></footer>
      </div>
      {signedIn && <MobileNav />}
    </div>
  );
}
