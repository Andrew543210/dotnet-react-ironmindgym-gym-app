import type { MessageKey } from '../../i18n/i18n';

interface Section {
  to: string;
  label: MessageKey;
}

export const sections: (Section & { number: string })[] = [
  { to: '/', label: 'nav.overview', number: '01' },
  { to: '/goals', label: 'nav.goals', number: '02' },
];
