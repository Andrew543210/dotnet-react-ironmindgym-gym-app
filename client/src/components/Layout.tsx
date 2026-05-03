import { Outlet } from 'react-router';
import { useI18n } from '../i18n/i18n';
import { useSession } from '../session';
import { Topbar } from './layout/Topbar';
import { useFocusAfterNavigation } from './layout/useFocusAfterNavigation';

export function Layout() {
  const { session } = useSession();
  const { t } = useI18n();
  const main = useFocusAfterNavigation();
  const signedIn = session !== null;

  return (
    <div className={signedIn ? undefined : 'public-shell'}>
      <a href="#main" className="skip-link">{t('nav.skip')}</a>
      <div className="page-shell">
        <Topbar signedIn={signedIn} />
        <main id="main" ref={main} tabIndex={-1} className="main-content">
          <Outlet />
        </main>
        <footer className="page-footer"><span>IronMind</span><span>{t('footer.motto')}</span></footer>
      </div>
    </div>
  );
}
