import { useState, type SubmitEvent } from 'react';
import { api } from '../api/client';
import type { Goal } from '../api/types/goals';
import { EmptyState, ErrorAlert, Glyph, PageState } from '../components/ui';
import { formatDay } from '../format';
import { useAction, useApi, usePageTitle } from '../hooks';
import { useI18n } from '../i18n/i18n';
import { useToday } from '../session';

function inOneMonth(today: string): string {
  const date = new Date(`${today}T12:00:00Z`);
  const day = date.getUTCDate();
  date.setUTCMonth(date.getUTCMonth() + 1);
  // January 31 has no counterpart in February, whose last day is taken instead.
  if (date.getUTCDate() !== day) date.setUTCDate(0);
  return date.toISOString().slice(0, 10);
}

export function GoalsPage() {
  const { t } = useI18n();
  usePageTitle(t('goals.title'));
  const today = useToday();
  const { data: goals, error: loadError, loading, reload } = useApi<Goal[]>('/api/goals');
  const [title, setTitle] = useState('');
  const [deadline, setDeadline] = useState<string>();
  const create = useAction();
  const change = useAction();

  function submit(event: SubmitEvent) {
    event.preventDefault();
    void create.run(async () => {
      await api.post('/api/goals', { title, deadline: deadline ?? inOneMonth(today) });
      setTitle((current) => (current === title ? '' : current));
      reload();
    });
  }

  function setCompleted(goal: Goal) {
    void change.run(async () => {
      await api.put(`/api/goals/${goal.id}/completed`, { completed: !goal.isCompleted });
      reload();
    });
  }

  function remove(goal: Goal) {
    if (!window.confirm(t('goals.confirmDelete', { title: goal.title }))) return;
    void change.run(async () => {
      await api.delete(`/api/goals/${goal.id}`);
      reload();
    });
  }

  function progressOf(goal: Goal) {
    if (goal.isCompleted) return t('goals.completed');
    return goal.deadline < today ? t('goals.overdue') : t('goals.inProgress');
  }

  return (
    <>
      <p className="eyebrow">{t('goals.eyebrow')}</p>
      <h1 className="h2">{t('goals.heading')}</h1>
      <div className="row g-4">
        <div className="col-lg-4">
          <div className="card"><div className="card-body">
            <h2 className="h4">{t('goals.next')}</h2>
            <p className="text-muted small">{t('goals.hint')}</p>
            <form className="row g-3" onSubmit={submit}>
              <ErrorAlert error={create.error} />
              <div className="col-12">
                <label htmlFor="title" className="form-label">{t('goals.what')}</label>
                <input id="title" className="form-control" placeholder={t('goals.placeholder')} required minLength={3} maxLength={80}
                  value={title} onChange={(e) => setTitle(e.target.value)} />
              </div>
              <div className="col-12">
                <label htmlFor="deadline" className="form-label">{t('goals.date')}</label>
                <input id="deadline" type="date" className="form-control" required min={today}
                  value={deadline ?? inOneMonth(today)} onChange={(e) => setDeadline(e.target.value)} />
              </div>
              <div className="col-12">
                <button className="btn btn-primary w-100" type="submit" disabled={create.busy}>{t('goals.add')} <Glyph>＋</Glyph></button>
              </div>
            </form>
          </div></div>
        </div>
        <div className="col-lg-8">
          <div className="card"><div className="card-body">
            <div className="section-heading mt-0">
              <h2 className="h4">{t('goals.list')}</h2>
              {goals && (
                <span className="text-muted small">{t('goals.done', { done: goals.filter((g) => g.isCompleted).length, total: goals.length })}</span>
              )}
            </div>
            <ErrorAlert error={change.error} />
            {!goals && <PageState error={loadError} loading={loading} />}
            {goals?.length === 0 && (
              <EmptyState title={t('goals.emptyTitle')}>{t('goals.emptyText')}</EmptyState>
            )}
            {goals?.map((goal) => (
              <div key={goal.id} className={`goal-row${goal.isCompleted ? ' completed' : ''}`}>
                <div>
                  <strong>{goal.title}</strong>
                  <p className="small text-muted mb-0">
                    {progressOf(goal)}
                    {' · '}{formatDay(goal.deadline)}
                  </p>
                </div>
                <div className="d-flex gap-2">
                  <button type="button" className="btn btn-outline-secondary btn-sm" disabled={change.busy} onClick={() => setCompleted(goal)}>
                    {goal.isCompleted ? t('goals.reopen') : <>{t('goals.complete')} <Glyph>✓</Glyph></>}
                  </button>
                  <button type="button" className="btn btn-outline-danger btn-sm" disabled={change.busy} onClick={() => remove(goal)}
                    aria-label={t('goals.deleteLabel', { title: goal.title })}>×</button>
                </div>
              </div>
            ))}
          </div></div>
        </div>
      </div>
    </>
  );
}
