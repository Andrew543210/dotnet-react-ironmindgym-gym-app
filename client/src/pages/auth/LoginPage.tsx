import { useState, type SubmitEvent } from 'react';
import { Link, Navigate, useLocation } from 'react-router';
import { api } from '../../api/client';
import type { Session } from '../../api/types/session';
import { Field } from '../../components/Field';
import { ErrorAlert } from '../../components/ui';
import { flash } from '../../flash';
import { textFields } from '../../forms';
import { useAction, usePageTitle } from '../../hooks';
import { useI18n, type PlainKey, type Text } from '../../i18n/i18n';
import { useSession, type SessionEnd } from '../../session';
import { AuthLayout } from './AuthLayout';

const farewells: Record<SessionEnd, { text: PlainKey; style: string }> = {
  expired: { text: 'errors.sessionEnded', style: 'alert-warning' },
  signedOut: { text: 'nav.signedOut', style: 'alert-success' },
  passwordChanged: { text: 'password.changed', style: 'alert-success' },
};

export function LoginPage() {
  const { t } = useI18n();
  usePageTitle(t('login.title'));
  const { session, endedBy, signedIn } = useSession();
  const location = useLocation();
  const [form, setForm] = useState({ email: '', password: '', rememberMe: false });
  const [welcome, setWelcome] = useState<Text>();
  const { busy, error, run } = useAction();
  const returnTo = (location.state as { from?: string } | null)?.from;
  if (session) {
    return <Navigate to={session.setupComplete ? (returnTo ?? '/') : '/setup'} replace state={welcome ? flash(welcome) : undefined} />;
  }
  const notice = endedBy ? farewells[endedBy] : undefined;

  function submit(event: SubmitEvent) {
    event.preventDefault();
    void run(async () => {
      const signedInSession = await api.post<Session>('/api/session/login', form);
      setWelcome({ key: 'login.welcome', params: { name: signedInSession.username } });
      signedIn(signedInSession);
    });
  }

  const field = textFields(form, setForm);

  return (
    <AuthLayout heading={t('login.heading')} intro={t('login.intro')}>
      {notice && !error && <div className={`alert ${notice.style}`} role="status">{t(notice.text)}</div>}
      <form className="row g-3" onSubmit={submit}>
        <ErrorAlert error={error} />
        <Field {...field('email')} label={t('common.email')} type="email" autoComplete="username" required maxLength={120} />
        <Field {...field('password')} label={t('common.password')} type="password" autoComplete="current-password" required maxLength={128} />
        <div className="col-12 form-check">
          <input id="rememberMe" type="checkbox" className="form-check-input"
            checked={form.rememberMe} onChange={(e) => setForm({ ...form, rememberMe: e.target.checked })} />
          <label htmlFor="rememberMe" className="form-check-label">{t('login.remember')}</label>
        </div>
        <div className="col-12 d-flex flex-wrap gap-2">
          <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? t('login.submitting') : t('login.submit')}</button>
          <Link to="/register" className="btn btn-outline-secondary">{t('login.register')}</Link>
        </div>
      </form>
    </AuthLayout>
  );
}
