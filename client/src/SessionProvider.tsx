import { useEffect, useMemo, useState, type ReactNode } from 'react';
import { api, forgetCsrfToken, whenSessionEnds } from './api/client';
import type { Session } from './api/types/session';
import { SessionContext, type SessionContextValue, type SessionState } from './session';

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
    return {
      ...state,
      signedIn(session) {
        forgetCsrfToken();
        setState({ loaded: true, session, endedBy: null });
      },
    };
  }, [state]);

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}
