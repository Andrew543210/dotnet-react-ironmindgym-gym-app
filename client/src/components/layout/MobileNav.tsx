import { useEffect, useState } from 'react';
import { Link, NavLink } from 'react-router';
import { useI18n } from '../../i18n/i18n';
import { Glyph } from '../ui';
import { otherSections, quickSections } from './navigation';

export function MobileNav() {
  const { t } = useI18n();
  const [moreOpen, setMoreOpen] = useState(false);
  const close = () => setMoreOpen(false);

  useEffect(() => {
    if (!moreOpen) return;
    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setMoreOpen(false);
    };
    document.addEventListener('keydown', onKeyDown);
    return () => document.removeEventListener('keydown', onKeyDown);
  }, [moreOpen]);

  return (
    <>
      <nav className="mobile-nav" aria-label={t('nav.quick')}>
        {quickSections.map((section) => (
          <NavLink key={section.to} to={section.to} end={section.to === '/'} onClick={close}>
            <b aria-hidden="true">{section.icon}</b>{t(section.label)}
          </NavLink>
        ))}
        <button type="button" aria-expanded={moreOpen} aria-controls="moreMenu" onClick={() => setMoreOpen((open) => !open)}>
          <b aria-hidden="true">•••</b>{t('nav.more')}
        </button>
      </nav>
      <nav id="moreMenu" className="more-menu" aria-label={t('nav.others')} hidden={!moreOpen}>
        {otherSections.map((section) => (
          <Link key={section.to} to={section.to} onClick={close}>{t(section.label)} <Glyph>↗</Glyph></Link>
        ))}
      </nav>
    </>
  );
}
