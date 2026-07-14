import type { Overview } from '../../api/types/dashboard';
import { SectionHeading } from '../../components/SectionHeading';
import { PageState } from '../../components/ui';
import { localFormat } from '../../format';
import { useApi, usePageTitle } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useAthlete } from '../../session';
import { Hero } from './Hero';
import { Milestones } from './Milestones';
import { RankCard } from './RankCard';
import { RecentWorkouts } from './RecentWorkouts';
import { ResearchNotes } from './ResearchNotes';
import { Summary } from './Summary';
import { TodayNutrition } from './TodayNutrition';

export function DashboardPage() {
  const { t } = useI18n();
  usePageTitle(t('nav.overview'));
  const { timeZone } = useAthlete();
  const { data, error, loading } = useApi<Overview>('/api/dashboard');
  if (!data) return <PageState error={error} loading={loading} title={t('nav.overview')} />;

  return (
    <>
      <div className="dashboard-greeting">
        <div>
          <p className="eyebrow">{t('dashboard.eyebrow')}</p>
          <h1 className="h2">{t('dashboard.greeting', { name: data.username })}</h1>
        </div>
        <span className="date-label">{localFormat(new Date(), timeZone, { weekday: 'long', month: 'long', day: 'numeric' })} · {timeZone}</span>
      </div>

      <Hero />
      <Summary data={data} />

      <SectionHeading title={t('dashboard.journey')} to="/progress" link={t('dashboard.viewProgress')} />
      <RankCard data={data} />

      <div className="row g-4 mt-1">
        <div className="col-lg-7">
          <SectionHeading title={t('dashboard.recent')} to="/workouts" link={t('dashboard.history')} />
          <RecentWorkouts workouts={data.recentWorkouts} />
        </div>
        <div className="col-lg-5">
          <SectionHeading title={t('dashboard.nutrition')} to="/nutrition" link={t('dashboard.logFood')} />
          <TodayNutrition intake={data.todayNutrition} />
        </div>
      </div>

      <SectionHeading title={t('dashboard.milestones')} to="/goals" link={t('dashboard.manageGoals')} />
      <Milestones goals={data.goals} />

      <div className="section-heading">
        <h2 className="h4">{t('dashboard.research')}</h2>
        <span className="small text-muted">{t('dashboard.researchNote')}</span>
      </div>
      <ResearchNotes notes={data.feedItems} />
    </>
  );
}
