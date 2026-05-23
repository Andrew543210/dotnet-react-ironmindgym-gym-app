import type { FriendCard } from '../../api/types/friends';
import { Phrase } from '../../components/Phrase';
import { formatNumber } from '../../format';
import { useI18n, type PlainKey } from '../../i18n/i18n';
import { FriendDetails } from './FriendDetails';

function statusOf(card: FriendCard): PlainKey {
  if (card.isFriend) return 'friends.statusFriend';
  if (card.requestReceived) return 'friends.statusIncoming';
  return card.requestSent ? 'friends.statusSent' : 'friends.statusNone';
}

function removalLabel(card: FriendCard): PlainKey {
  if (card.isFriend) return 'friends.remove';
  return card.requestSent ? 'friends.cancel' : 'friends.decline';
}

interface FriendSummaryProps {
  friend: FriendCard;
  busy: boolean;
  onAccept: (friend: FriendCard) => void;
  onAdd: (friend: FriendCard) => void;
  onRemove: (friend: FriendCard) => void;
}

export function FriendSummary({ friend, busy, onAccept, onAdd, onRemove }: FriendSummaryProps) {
  const { t } = useI18n();
  const unrelated = !friend.isFriend && !friend.requestSent && !friend.requestReceived;
  return (
    <div className="card mb-3"><div className="card-body">
      <div>
        <h2 className="fs-6 fw-bold text-break mb-0">{friend.username}</h2>
        <div className="small text-muted">{t('friends.status', { status: t(statusOf(friend)) })}</div>
        {friend.isFriend && (
          <div className="small text-muted">
            <Phrase text="friends.avgKcal" parts={{ kcal: <span className="metric">{formatNumber(friend.averageKcal)}</span> }} />
          </div>
        )}
      </div>

      <div className="d-flex flex-wrap gap-2 mt-3">
        {friend.requestReceived && (
          <button type="button" className="btn btn-primary btn-sm" disabled={busy} onClick={() => onAccept(friend)}>{t('friends.accept')}</button>
        )}
        {unrelated ? (
          <button type="button" className="btn btn-primary btn-sm" disabled={busy} onClick={() => onAdd(friend)}>{t('friends.add')}</button>
        ) : (
          <button type="button" className="btn btn-outline-secondary btn-sm" disabled={busy} onClick={() => onRemove(friend)}>
            {t(removalLabel(friend))}
          </button>
        )}
      </div>

      {friend.isFriend && <FriendDetails friend={friend} />}
    </div></div>
  );
}
