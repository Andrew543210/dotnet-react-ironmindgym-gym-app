import type { ReactNode } from 'react';
import { useI18n } from '../../i18n/i18n';

export function AuthLayout({ heading, intro, children }: { heading: string; intro: string; children: ReactNode }) {
  const { t } = useI18n();
  return (
    <div className="auth-layout">
      <div className="auth-story">
        <p className="eyebrow">{t('auth.eyebrow')}</p>
        <p className="story-title">{t('auth.story1')}<br />{t('auth.story2')}<br />{t('auth.story3')}</p>
        <p>{t('auth.storyText')}</p>
      </div>
      <div className="auth-form">
        <p className="eyebrow">{t('auth.formEyebrow')}</p>
        <h1 className="h2">{heading}</h1>
        <p className="text-muted small mb-4">{intro}</p>
        {children}
      </div>
    </div>
  );
}
