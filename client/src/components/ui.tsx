import type { ReactNode } from 'react';
import { errorMessages } from '../api/client';
import { useI18n } from '../i18n/i18n';

export function ErrorAlert({ error }: { error: unknown }) {
  if (!error) return null;
  const messages = errorMessages(error);
  return (
    <div className="alert alert-danger" role="alert">
      {messages.length === 1 ? messages[0] : (
        <ul className="mb-0">
          {messages.map((message) => <li key={message}>{message}</li>)}
        </ul>
      )}
    </div>
  );
}

export function PageLoading() {
  const { t } = useI18n();
  return <p className="text-muted" role="status">{t('common.loading')}</p>;
}

// A page without a heading until its data comes passes `title`, so it always has its h1.
export function PageState({ error, loading, title }: { error: unknown; loading: boolean; title?: string }) {
  let state: ReactNode = null;
  if (error) state = <ErrorAlert error={error} />;
  else if (loading) state = <PageLoading />;
  if (title === undefined) return state;
  return (
    <>
      <h1 className="h2">{title}</h1>
      {state}
    </>
  );
}

export function EmptyState({ title, children }: { title: string; children: ReactNode }) {
  return (
    <div className="empty-state">
      <strong>{title}</strong>
      {children}
    </div>
  );
}

export function Glyph({ children }: { children: string }) {
  return <span aria-hidden="true">{children}</span>;
}

interface ResponsiveTableProps {
  label: string;
  children: ReactNode;
  className?: string;
}

// A wide table scrolls on a phone, so it takes the focus and has a name: the keyboard can then scroll it as well.
export function ResponsiveTable({ label, children, className = 'table table-sm' }: ResponsiveTableProps) {
  return (
    <div className="table-responsive" role="group" aria-label={label} tabIndex={0}>
      <table className={className}>{children}</table>
    </div>
  );
}
