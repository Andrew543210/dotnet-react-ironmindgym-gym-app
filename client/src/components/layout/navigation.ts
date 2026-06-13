import type { MessageKey } from '../../i18n/i18n';

interface Section {
  to: string;
  label: MessageKey;
}

export const sections: (Section & { number: string })[] = [
  { to: '/', label: 'nav.overview', number: '01' },
  { to: '/workouts', label: 'nav.workout', number: '02' },
  { to: '/progress', label: 'nav.progress', number: '03' },
  { to: '/goals', label: 'nav.goals', number: '04' },
  { to: '/friends', label: 'nav.friends', number: '05' },
];

export const quickSections: (Section & { icon: string })[] = [
  { to: '/', label: 'nav.home', icon: '⌂' },
  { to: '/workouts', label: 'nav.workout', icon: '＋' },
  { to: '/progress', label: 'nav.progress', icon: '↗' },
];

export const otherSections: Section[] = [
  ...sections.filter((section) => !quickSections.some((quick) => quick.to === section.to)),
];
