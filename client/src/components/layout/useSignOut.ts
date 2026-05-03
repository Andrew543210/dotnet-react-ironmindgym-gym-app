import { useState } from 'react';
import { usePageAddress } from '../../flash';
import { useAction } from '../../hooks';
import { useSession } from '../../session';

// A failed sign-out is reported on the page it was tried from, like a flash message.
export function useSignOut() {
  const { signOut } = useSession();
  const { busy, error, run } = useAction();
  const page = usePageAddress();
  const [triedFrom, setTriedFrom] = useState<string>();

  function start() {
    setTriedFrom(page);
    void run(signOut);
  }

  return { busy, error: triedFrom === page ? error : undefined, start };
}
