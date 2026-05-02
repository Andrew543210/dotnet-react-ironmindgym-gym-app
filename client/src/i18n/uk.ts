import type { Translation } from './i18n';

// The athlete is addressed as «ви», which also keeps the texts free of gendered forms.
export const uk: Translation = {
  'common.exercise': 'Вправа',

  'unit.kg': '{value} кг',

  'count.sets': { one: '{count} підхід', few: '{count} підходи', many: '{count} підходів', other: '{count} підходу' },
};
