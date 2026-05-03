import type { Translation } from './i18n';

// The athlete is addressed as «ви», which also keeps the texts free of gendered forms.
export const uk: Translation = {
  'common.exercise': 'Вправа',
  'common.email': 'Електронна пошта',
  'common.password': 'Пароль',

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

  'auth.eyebrow': 'Тренування за тренуванням',
  'auth.story1': 'Приходьте.',
  'auth.story2': 'Ставайте сильнішими.',
  'auth.story3': 'Повторюйте.',
  'auth.storyText': 'Одне місце для тренувань, харчування й кожної маленької перемоги на шляху.',
  'auth.formEyebrow': 'Ваш наступний розділ',
  'login.title': 'Вхід',
  'login.heading': 'З поверненням',
  'login.intro': 'Продовжуйте з того місця, де зупинилися.',
  'login.remember': 'Запам’ятати мене',
  'login.submit': 'Увійти',
  'login.submitting': 'Вхід…',
  'login.welcome': 'Вітаємо, {name}!',
  'settings.saved': 'Профіль оновлено.',
};
