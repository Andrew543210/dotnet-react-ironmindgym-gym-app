import { createContext } from 'react';
import type { Session } from './api/types/session';

export type SessionEnd = 'expired';

export interface SessionState {
  loaded: boolean;
  session: Session | null;
  endedBy: SessionEnd | null;
}

export interface SessionContextValue extends SessionState {
  signedIn: (session: Session) => void;
}

export const SessionContext = createContext<SessionContextValue | null>(null);
