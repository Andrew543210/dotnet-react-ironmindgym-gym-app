import { useEffect, useState } from 'react';
import type { LoggerOptions } from '../../api/types/workouts';
import { PageState } from '../../components/ui';
import { useApi } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';
import type { StoredValue } from './draft';
import { WorkoutLogger } from './logger/WorkoutLogger';
import { readServerDraft } from './serverDraft';

export function WorkoutLoggerPage() {
  const athlete = useAthlete();
  const { t } = useI18n();
  const { data, error, loading } = useApi<LoggerOptions>('/api/workouts/logger');
  const [serverCopy, setServerCopy] = useState<{ value: StoredValue | null; known: boolean }>();
  useEffect(() => {
    let active = true;
    readServerDraft().then(
      (value) => active && setServerCopy({ value, known: true }),
      () => active && setServerCopy({ value: null, known: false }),
    );
    return () => {
      active = false;
    };
  }, []);
  return (
    <>
      <h1 className="h2">{t('workouts.title')}</h1>
      <p className="mb-3 text-muted">{t('logger.intro')}</p>
      {data && serverCopy
        ? <WorkoutLogger options={data} userId={athlete.id} serverCopy={serverCopy.value} syncWithServer={serverCopy.known} />
        : <PageState error={error} loading={loading || !serverCopy} />}
    </>
  );
}
