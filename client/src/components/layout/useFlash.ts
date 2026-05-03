import { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router';
import { usePageAddress, type FlashState } from '../../flash';

// The message is taken out of the history entry, so a reload or a later visit does not show it again.
export function useFlash(): FlashState {
  const location = useLocation();
  const navigate = useNavigate();
  const { message, ...rest } = (location.state ?? {}) as FlashState & Record<string, unknown>;
  const incoming = message !== undefined;
  const page = usePageAddress();
  const [flash, setFlash] = useState<FlashState & { page?: string }>({});

  if (incoming && (message !== flash.message || page !== flash.page)) {
    setFlash({ message, page });
  } else if (!incoming && flash.page !== undefined && flash.page !== page) {
    setFlash({});
  }

  useEffect(() => {
    if (!incoming) return;
    const { pathname, search, hash } = location;
    void navigate({ pathname, search, hash }, { replace: true, state: Object.keys(rest).length ? rest : null });
  });

  return flash;
}
