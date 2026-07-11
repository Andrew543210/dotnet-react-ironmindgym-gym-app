import { Field } from '../../components/Field';
import { useTypedText } from '../../hooks';
import { useI18n } from '../../i18n/i18n';
import { useToday } from '../../session';

const YEARS_BACK = 5;

function yearsBefore(day: string, years: number): string {
  return `${Number(day.slice(0, 4)) - years}${day.slice(4)}`;
}

// Typing a date passes through other ones, such as the year 0002: only a day the journal accepts is opened,
// and an unfinished date is replaced by the open day when the field is left.
export function DayPicker({ day, hint, onChoose }: { day: string; hint?: string; onChoose: (day: string) => void }) {
  const { t } = useI18n();
  const today = useToday();
  const [text, setText] = useTypedText(day);
  const earliest = yearsBefore(today, YEARS_BACK);

  function change(typed: string) {
    setText(typed);
    if (typed >= earliest && typed <= today) onChoose(typed);
  }

  return (
    <Field id="date" type="date" label={t('nutrition.date')} column="col-12 col-md-4 mb-3" min={earliest} max={today} hint={hint}
      value={text} onChange={(e) => change(e.target.value)} onBlur={() => setText(day)} />
  );
}
