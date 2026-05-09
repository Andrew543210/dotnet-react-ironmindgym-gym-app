import type { MessageKey } from '../../i18n/i18n';

interface Section {
  to: string;
  label: MessageKey;
}

export const sections: (Section & { number: string })[] = [
  { to: '/', label: 'nav.overview', number: '01' },
  { to: '/goals', label: 'nav.goals', number: '02' },
];

export const quickSections: (Section & { icon: string })[] = [
  { to: '/', label: 'nav.home', icon: '⌂' },
];

export const otherSections: Section[] = [
  ...sections.filter((section) => !quickSections.some((quick) => quick.to === section.to)),
];
