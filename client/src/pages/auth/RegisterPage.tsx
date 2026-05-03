import { useState, type SubmitEvent } from 'react';
import { Link, Navigate } from 'react-router';
import { api, FormError } from '../../api/client';
import type { Session } from '../../api/types/session';
import { Field, NumberField } from '../../components/Field';
import { ErrorAlert } from '../../components/ui';
import { flash } from '../../flash';
import { deviceTimeZone } from '../../format';
import { USERNAME_PATTERN, textFields } from '../../forms';
import { useAction, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useSession } from '../../session';
import { AuthLayout } from './AuthLayout';

export function RegisterPage() {
  const { t } = useI18n();
  usePageTitle(t('register.title'));
  const { session, signedIn } = useSession();
  const [form, setForm] = useState({ username: '', email: '', age: '', password: '', confirmPassword: '' });
  const [created, setCreated] = useState(false);
  const { busy, error, run, setError } = useAction();
  if (session) {
    return <Navigate to={session.setupComplete ? '/' : '/setup'} replace state={created ? flash({ key: 'register.done' }) : undefined} />;
  }

  function submit(event: SubmitEvent) {
    event.preventDefault();
    if (form.password !== form.confirmPassword) {
      setError(new FormError({ key: 'register.mismatch' }));
      return;
    }
    void run(async () => {
      const account = await api.post<Session>('/api/session/register', {
        ...form,
        age: Number(form.age),
        timeZone: deviceTimeZone() || null,
      });
      setCreated(true);
      signedIn(account);
    });
  }

  const field = textFields(form, setForm);

  return (
    <AuthLayout heading={t('register.heading')} intro={t('register.intro')}>
      <form className="row g-3" onSubmit={submit}>
        <ErrorAlert error={error} />
        <Field {...field('username')} label={t('common.username')} hint={t('register.usernameHint')}
          autoComplete="nickname" required minLength={2} maxLength={50} pattern={USERNAME_PATTERN} />
        <Field {...field('email')} label={t('common.email')} type="email" autoComplete="username" required maxLength={120} />
        <NumberField {...field('age')} label={t('register.age')} required min={12} max={100} />
        <Field {...field('password')} label={t('common.password')} hint={t('register.passwordHint')}
          type="password" autoComplete="new-password" required minLength={10} maxLength={128} />
        <Field {...field('confirmPassword')} label={t('register.confirm')} type="password" autoComplete="new-password" required maxLength={128} />
        <div className="col-12 d-flex flex-wrap gap-2">
          <button type="submit" className="btn btn-success" disabled={busy}>{busy ? t('register.submitting') : t('register.submit')}</button>
          <Link to="/login" className="btn btn-outline-secondary">{t('register.back')}</Link>
        </div>
      </form>
    </AuthLayout>
  );
}
