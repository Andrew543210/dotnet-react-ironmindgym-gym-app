import { useState } from 'react';
import { useSearchParams } from 'react-router';
import type { NutritionDay } from '../../api/types/nutrition';
import { PageState } from '../../components/ui';
import { formatDay } from '../../format';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useToday } from '../../session';
import { DayAdvice } from './DayAdvice';
import { DayForm, type DayChange } from './DayForm';
import { DayPicker } from './DayPicker';
import { RecentEntries } from './RecentEntries';
import { Targets } from './Targets';

export function NutritionPage() {
  const { t } = useI18n();
  usePageTitle(t('nutrition.title'));
  const today = useToday();
  const [params, setParams] = useSearchParams();
  const date = params.get('date') ?? today;
  const { data, error, loading, reload } = useApi<NutritionDay>(`/api/nutrition?date=${encodeURIComponent(date)}`);
  const [change, setChange] = useState<DayChange>();

  function choose(day: string) {
    setChange(undefined);
    setParams(day === today ? {} : { date: day }, { replace: true });
  }

  return (
    <>
      <p className="eyebrow">{t('nutrition.eyebrow')}</p>
      <h1 className="h2">{t('nutrition.heading')}</h1>
      <p className="text-muted">{t('nutrition.intro')}</p>
      {change && (
        <div className="alert alert-success" role="status">
          {change.deleted ? t('nutrition.deleted') : t('nutrition.saved', { date: formatDay(change.day) })}
        </div>
      )}
      <DayPicker day={date} hint={data && !data.isLogged ? t('nutrition.notLogged') : undefined} onChoose={choose} />
      {!data && <PageState error={error} loading={loading} />}
      {data && (
        <>
          {/* A day that is logged or deleted starts the form again from what the server now holds. */}
          <DayForm key={`${data.date}:${data.isLogged}`} day={data} onChanged={(next) => { setChange(next); reload(); }} />
          <Targets advice={data.advice} />
          {data.isLogged && <DayAdvice day={data} />}
          <RecentEntries day={data} onChoose={choose} />
        </>
      )}
    </>
  );
}
