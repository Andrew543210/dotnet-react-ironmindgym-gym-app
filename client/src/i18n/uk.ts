import type { Translation } from './i18n';

// The athlete is addressed as «ви», which also keeps the texts free of gendered forms.
export const uk: Translation = {
  'common.exercise': 'Вправа',

  'unit.kg': '{value} кг',

  'count.sets': { one: '{count} підхід', few: '{count} підходи', many: '{count} підходів', other: '{count} підходу' },

  'errors.sessionEnded': 'Сесія завершилася. Увійдіть знову.',
  'errors.generic': 'Щось пішло не так. Спробуйте ще раз.',
  'errors.offline': 'Немає з’єднання із сервером. Перевірте мережу й спробуйте ще раз.',
  'errors.tooMany': 'Забагато спроб. Зачекайте хвилину й спробуйте ще раз.',
  'errors.notFound': 'Не знайдено. Можливо, це вже видалено.',
  'errors.server': 'Сервер не зміг це виконати. Спробуйте ще раз.',
  'errors.request': 'Цей запит не вдалося виконати.',
  'errors.requestFailed': 'Запит не вдався ({status}).',
  'nav.skip': 'Перейти до вмісту',
  'topbar.journal': 'Ваш особистий щоденник тренувань',
  'topbar.public': 'Тренуйтеся. Записуйте. Прогресуйте.',
  'footer.motto': 'Прогрес у кожного свій. Не зупиняйтеся.',

  'notFound.title': 'Не знайдено',
  'notFound.text': 'Такої сторінки немає.',
  'notFound.back': 'Повернутися до огляду',
  'login.welcome': 'Вітаємо, {name}!',
  'settings.saved': 'Профіль оновлено.',
};
