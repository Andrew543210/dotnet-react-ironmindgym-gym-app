import { useNow } from '../../../hooks';
import { clockText } from '../draft';

// The clock is derived from a timestamp, so a throttled background tab shows the right value when it returns.

export function SessionClock({ startedAt }: { startedAt: number }) {
  const now = useNow(500);
  return <strong className="metric">{clockText(Math.max(0, Math.floor((now - startedAt) / 1000)))}</strong>;
}
