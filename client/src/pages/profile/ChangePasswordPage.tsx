import { useState, type SubmitEvent } from 'react';
import { api, FormError } from '../../api/client';
import { Field } from '../../components/Field';
import { ErrorAlert } from '../../components/ui';
import { textFields } from '../../forms';
import { useAction, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useSession } from '../../session';

export function ChangePasswordPage() {
  const { t } = useI18n();
  usePageTitle(t('password.title'));
  const { signedOut } = useSession();
  const [form, setForm] = useState({ currentPassword: '', newPassword: '', confirmPassword: '' });
  const { busy, error, run, setError } = useAction();

  function submit(event: SubmitEvent) {
    event.preventDefault();
    if (form.newPassword !== form.confirmPassword) {
      setError(new FormError({ key: 'register.mismatch' }));
      return;
    }
    void run(async () => {
      await api.put('/api/profile/password', form);
      signedOut('passwordChanged');
    });
  }

  const field = textFields(form, setForm);

  return (
    <>
      <p className="eyebrow">{t('password.eyebrow')}</p>
      <h1 className="h2">{t('password.title')}</h1>
      <div className="card narrow-card"><div className="card-body">
        <p className="text-muted small">{t('password.hint')}</p>
        <form className="row g-3" onSubmit={submit}>
          <ErrorAlert error={error} />
          <Field {...field('currentPassword')} label={t('password.current')} type="password" autoComplete="current-password" required maxLength={128} />
          <Field {...field('newPassword')} label={t('password.new')} type="password" autoComplete="new-password" required minLength={10} maxLength={128} />
          <Field {...field('confirmPassword')} label={t('password.confirm')} type="password" autoComplete="new-password" required minLength={10} maxLength={128} />
          <div className="col-12">
            <button type="submit" className="btn btn-primary" disabled={busy}>{busy ? t('common.saving') : t('password.submit')}</button>
          </div>
        </form>
      </div></div>
    </>
  );
}
