import { createContext, useContext, useSyncExternalStore } from 'react';
import type { Session } from './api/types/session';
import { localDay } from './format';

export type SessionEnd = 'expired' | 'signedOut' | 'passwordChanged';

export interface SessionState {
  loaded: boolean;
  // Why it is not known whether anyone is signed in.
  error: unknown;
  session: Session | null;
  endedBy: SessionEnd | null;
}

export interface SessionContextValue extends SessionState {
  signedIn: (session: Session) => void;
  signedOut: (reason: SessionEnd) => void;
  signOut: () => Promise<void>;
  refresh: () => Promise<void>;
}

export const SessionContext = createContext<SessionContextValue | null>(null);

export function useSession(): SessionContextValue {
  const value = useContext(SessionContext);
  if (!value) throw new Error('useSession must be used inside SessionProvider.');
  return value;
}

export function useAthlete(): Session {
  const { session } = useSession();
  if (!session) throw new Error('useAthlete must be used on a page that requires a session.');
  return session;
}

function subscribeToReturn(onReturn: () => void) {
  document.addEventListener('visibilitychange', onReturn);
  window.addEventListener('focus', onReturn);
  return () => {
    document.removeEventListener('visibilitychange', onReturn);
    window.removeEventListener('focus', onReturn);
  };
}

// The athlete's current day; a tab left open past midnight moves to the new day when the athlete returns to it.
export function useToday(): string {
  const { timeZone } = useAthlete();
  return useSyncExternalStore(subscribeToReturn, () => localDay(new Date(), timeZone));
}
