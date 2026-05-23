import { useLocation, useNavigate } from 'react-router';
import type { Text } from './i18n/i18n';

// The message travels as a text key, so it follows a change of the interface language.
export interface FlashState {
  message?: Text;
}

export function flash(message: Text): FlashState {
  return { message };
}

// The address of the page on screen, so a message can stay with the page it belongs to.
export function usePageAddress(): string {
  const { pathname, search } = useLocation();
  return pathname + search;
}

export function useFlashHere(): (message: Text) => void {
  const navigate = useNavigate();
  const address = usePageAddress();
  return (message) => void navigate(address, { replace: true, state: flash(message) });
}
