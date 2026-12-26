import { Navigate, Outlet, useLocation } from 'react-router';
import { useAction } from '../hooks';
import { useI18n } from '../i18n/i18n';
import { useSession } from '../session';
import { ErrorAlert, PageLoading } from './ui';

// The athlete may well be signed in, so a failed request asks for another try and not for the password.
function SessionUnknown() {
  const { t } = useI18n();
  const { error, refresh } = useSession();
  const retry = useAction();
  return (
    <>
      <ErrorAlert error={retry.error ?? error} />
      <button type="button" className="btn btn-primary" disabled={retry.busy} onClick={() => void retry.run(refresh)}>{t('common.retry')}</button>
    </>
  );
}

export function RequireSession() {
  const { loaded, error, session } = useSession();
  const location = useLocation();
  if (!loaded) return <PageLoading />;
  if (error) return <SessionUnknown />;
  if (!session) return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />;
  if (!session.setupComplete && location.pathname !== '/setup') return <Navigate to="/setup" replace />;
  return <Outlet />;
}
