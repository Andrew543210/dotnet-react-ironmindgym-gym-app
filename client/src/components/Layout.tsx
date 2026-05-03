import { Outlet } from 'react-router';
import { useI18n } from '../i18n/i18n';
import { useSession } from '../session';
import { Topbar } from './layout/Topbar';
import { useFlash } from './layout/useFlash';
import { useFocusAfterNavigation } from './layout/useFocusAfterNavigation';

export function Layout() {
  const { session } = useSession();
  const { t, show } = useI18n();
  const flash = useFlash();
  const main = useFocusAfterNavigation();
  const signedIn = session !== null;

  return (
    <div className={signedIn ? undefined : 'public-shell'}>
      <a href="#main" className="skip-link">{t('nav.skip')}</a>
      <div className="page-shell">
        <Topbar signedIn={signedIn} />
        <main id="main" ref={main} tabIndex={-1} className="main-content">
          {flash.message && <div className="alert alert-success" role="status">{show(flash.message)}</div>}
          <Outlet />
        </main>
        <footer className="page-footer"><span>IronMind</span><span>{t('footer.motto')}</span></footer>
      </div>
    </div>
  );
}
