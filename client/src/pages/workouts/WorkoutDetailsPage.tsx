import { useNavigate, useParams } from 'react-router';
import { api } from '../../api/client';
import type { WorkoutDetails } from '../../api/types/workouts';
import { ErrorAlert, PageState } from '../../components/ui';
import { flash } from '../../flash';
import { useAction, useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { WorkoutReactions } from './WorkoutReactions';
import { WorkoutSessionView } from './WorkoutSessionView';

export function WorkoutDetailsPage() {
  const { t } = useI18n();
  usePageTitle(t('workoutDetails.title'));
  const navigate = useNavigate();
  const id = Number(useParams().id);
  const { data, error, loading, reload } = useApi<WorkoutDetails>(`/api/workouts/${id}`);
  const remove = useAction();

  function deleteWorkout() {
    if (!window.confirm(t('workoutDetails.confirmDelete'))) return;
    void remove.run(async () => {
      await api.delete(`/api/workouts/${id}`);
      void navigate('/workouts', { state: flash({ key: 'workoutDetails.deleted' }) });
    });
  }

  return (
    <>
      <h1 className="h2">{t('workoutDetails.title')}</h1>
      {!data ? <PageState error={error} loading={loading} /> : (
        <>
          <WorkoutSessionView workout={data} />
          <WorkoutReactions workout={data} onComment={async (text) => {
            await api.post(`/api/workouts/${id}/comments`, { text });
            reload();
          }} />
          <div className="mt-4">
            <ErrorAlert error={remove.error} />
            <button className="btn btn-outline-danger" type="button" disabled={remove.busy} onClick={deleteWorkout}>{t('workoutDetails.delete')}</button>
          </div>
        </>
      )}
    </>
  );
}
