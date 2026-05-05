import { Link } from 'react-router';
import type { Overview } from '../../api/types/dashboard';
import { Glyph } from '../../components/ui';
import { formatDay } from '../../format';
import { useI18n } from '../../i18n/i18n';

export function Milestones({ goals }: { goals: Overview['goals'] }) {
  const { t } = useI18n();
  return (
    <div className="card"><div className="card-body">
      {goals.length === 0 && (
        <p className="text-muted mb-0">{t('dashboard.noGoals')} <Link to="/goals">{t('dashboard.firstGoal')} <Glyph>→</Glyph></Link></p>
      )}
      {goals.map((goal) => (
        <div className="goal-row" key={goal.id}>
          <strong>{goal.title}</strong>
          <span className="small text-muted">{formatDay(goal.deadline, { month: 'short', day: 'numeric' })}</span>
        </div>
      ))}
    </div></div>
  );
}
