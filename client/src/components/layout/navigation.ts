import type { MessageKey } from '../../i18n/i18n';

interface Section {
  to: string;
  label: MessageKey;
}

export const sections: (Section & { number: string })[] = [
  { to: '/', label: 'nav.overview', number: '01' },
  { to: '/workouts', label: 'nav.workout', number: '02' },
  { to: '/exercises', label: 'nav.exercises', number: '03' },
  { to: '/progress', label: 'nav.progress', number: '04' },
  { to: '/nutrition', label: 'nav.nutrition', number: '05' },
  { to: '/statistics', label: 'nav.statistics', number: '06' },
  { to: '/goals', label: 'nav.goals', number: '07' },
  { to: '/awards', label: 'nav.awards', number: '08' },
  { to: '/friends', label: 'nav.friends', number: '09' },
];

export const quickSections: (Section & { icon: string })[] = [
  { to: '/', label: 'nav.home', icon: '⌂' },
  { to: '/workouts', label: 'nav.workout', icon: '＋' },
  { to: '/progress', label: 'nav.progress', icon: '↗' },
  { to: '/nutrition', label: 'nav.nutrition', icon: '◉' },
];

export const otherSections: Section[] = [
  ...sections.filter((section) => !quickSections.some((quick) => quick.to === section.to)),
  { to: '/profile', label: 'nav.profile' },
];
