import type { LoggerOptions } from '../../api/types/workouts';
import { PageState } from '../../components/ui';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';
import { WorkoutLogger } from './logger/WorkoutLogger';

export function WorkoutLoggerPage() {
  const athlete = useAthlete();
  const { t } = useI18n();
  usePageTitle(t('workouts.title'));
  const { data, error, loading } = useApi<LoggerOptions>('/api/workouts/logger');
  return (
    <>
      <h1 className="h2">{t('workouts.title')}</h1>
      <p className="mb-3 text-muted">{t('logger.intro')}</p>
      {data ? <WorkoutLogger options={data} userId={athlete.id} /> : <PageState error={error} loading={loading} />}
    </>
  );
}
