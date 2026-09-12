import { Link, NavLink } from 'react-router';
import { useI18n } from '../../i18n/i18n';
import { sections } from './navigation';

function SidebarLink({ to, mark, label }: { to: string; mark: string; label: string }) {
  return (
    <NavLink to={to} end={to === '/'} className={({ isActive }) => `sidebar-link${isActive ? ' active' : ''}`}>
      <span className="nav-number" aria-hidden="true">{mark}</span>{label}
    </NavLink>
  );
}

export function Sidebar() {
  const { t } = useI18n();
  return (
    <aside className="sidebar">
      <Link className="brand" to="/">
        <img src="/images/logo.jpg" alt="" />
        <span>IronMind<small>{t('brand.tagline')}</small></span>
      </Link>
      <p className="nav-caption">{t('nav.caption')}</p>
      <nav aria-label={t('nav.main')}>
        {sections.map((section) => <SidebarLink key={section.to} to={section.to} mark={section.number} label={t(section.label)} />)}
      </nav>
      <div className="sidebar-bottom">
        <p>{t('nav.motto1')}<br /><strong>{t('nav.motto2')}</strong></p>
        <SidebarLink to="/profile" mark="↗" label={t('nav.profile')} />
      </div>
    </aside>
  );
}
