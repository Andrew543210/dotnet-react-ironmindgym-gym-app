import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react';
import { actAs, api, ApiError, whenSessionEnds } from './api/client';
import type { Session } from './api/types/session';
import { currentLanguage, setLanguage } from './i18n/language';
import { draftStore } from './pages/workouts/draftStore';
import { settleServerDrafts } from './pages/workouts/serverDraft';
import { SessionContext, type SessionContextValue, type SessionEnd, type SessionState } from './session';

// The account's saved language wins after sign-in, so every device shows the same one.
function adoptLanguage(session: Session | null | undefined) {
  if (!session) return;
  if (session.language) setLanguage(session.language);
  else api.put('/api/profile/language', { language: currentLanguage() }).catch(() => undefined);
}

const readSession = () => api.get<Session | undefined>('/api/session');

export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<SessionState>({ loaded: false, error: null, session: null, endedBy: null });

  const show = useCallback((session: Session | undefined) => {
    actAs(session?.id ?? null);
    adoptLanguage(session);
    setState({ loaded: true, error: null, session: session ?? null, endedBy: null });
  }, []);

  useEffect(() => {
    whenSessionEnds(() => {
      actAs(null);
      setState({ loaded: true, error: null, session: null, endedBy: 'expired' });
    });
    readSession().then(show, (error: unknown) => setState((current) => ({ ...current, loaded: true, error })));
  }, [show]);

  const value = useMemo<SessionContextValue>(() => {
    const signedOut = (reason: SessionEnd) => {
      actAs(null);
      setState({ loaded: true, error: null, session: null, endedBy: reason });
    };
    return {
      ...state,
      signedIn: show,
      signedOut,
      async signOut() {
        const userId = state.session?.id;
        await settleServerDrafts();
        try {
          await api.post('/api/session/logout');
        } catch (failure) {
          // A session that has already ended needs no sign-out; any other failure leaves the athlete signed in.
          if (!(failure instanceof ApiError && failure.status === 401)) throw failure;
        }
        // A shared device keeps no workout of the athlete who left, unless it has sets the server never received.
        if (userId !== undefined) draftStore(userId).forgetIfSent();
        signedOut('signedOut');
      },
      async refresh() {
        show(await readSession());
      },
    };
  }, [state, show]);

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}
