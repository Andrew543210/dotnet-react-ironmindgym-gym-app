import { Link } from 'react-router';
import { Glyph } from '../../components/ui';
import { useI18n } from '../../i18n/i18n';

export function Hero() {
  const { t } = useI18n();
  return (
    <section className="dashboard-hero" aria-label={t('dashboard.heroLabel')}>
      <img src="/images/photo.jpg" alt="" />
      <div className="hero-copy">
        <p className="eyebrow">{t('dashboard.heroEyebrow')}</p>
        <p className="hero-title">{t('dashboard.hero1')}<br />{t('dashboard.hero2')}</p>
        <p>{t('dashboard.heroText')}</p>
        <Link className="btn btn-primary mt-2" to="/workouts/new">{t('dashboard.start')} <Glyph>↗</Glyph></Link>
      </div>
    </section>
  );
}
