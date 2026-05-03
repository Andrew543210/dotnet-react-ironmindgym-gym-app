import { useEffect, useMemo, useState, type ReactNode } from 'react';
import { api, ApiError, forgetCsrfToken, whenSessionEnds } from './api/client';
import type { Session } from './api/types/session';
import { SessionContext, type SessionContextValue, type SessionEnd, type SessionState } from './session';

export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<SessionState>({ loaded: false, session: null, endedBy: null });

  useEffect(() => {
    whenSessionEnds(() => {
      forgetCsrfToken();
      setState({ loaded: true, session: null, endedBy: 'expired' });
    });
    let active = true;
    api.get<Session | undefined>('/api/session').then(
      (session) => {
        if (!active) return;
        setState({ loaded: true, session: session ?? null, endedBy: null });
      },
      () => active && setState((current) => ({ ...current, loaded: true })),
    );
    return () => {
      active = false;
    };
  }, []);

  const value = useMemo<SessionContextValue>(() => {
    const signedOut = (reason: SessionEnd) => {
      forgetCsrfToken();
      setState({ loaded: true, session: null, endedBy: reason });
    };
    return {
      ...state,
      signedIn(session) {
        forgetCsrfToken();
        setState({ loaded: true, session, endedBy: null });
      },
      async signOut() {
        try {
          await api.post('/api/session/logout');
        } catch (failure) {
          // A session that has already ended needs no sign-out; any other failure leaves the athlete signed in.
          if (!(failure instanceof ApiError && failure.status === 401)) throw failure;
        }
        signedOut('signedOut');
      },
    };
  }, [state]);

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}
