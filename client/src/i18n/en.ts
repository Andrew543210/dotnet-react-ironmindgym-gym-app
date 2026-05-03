// Every key needs a Ukrainian text in uk.ts; the compiler checks it.
export const en = {
  'common.exercise': 'Exercise',
  'common.email': 'Email',
  'common.password': 'Password',

  'unit.kg': '{value} kg',

  'count.sets': { one: '{count} set', other: '{count} sets' },

  'errors.sessionEnded': 'Your session has ended. Sign in again.',
  'errors.generic': 'Something went wrong. Please try again.',
  'errors.offline': 'No connection to the server. Check your network and try again.',
  'errors.tooMany': 'Too many attempts. Wait a minute and try again.',
  'errors.notFound': 'Not found. It may have been deleted.',
  'errors.server': 'The server could not complete this. Please try again.',
  'errors.request': 'This request could not be completed.',
  'errors.requestFailed': 'Request failed ({status}).',
  'nav.skip': 'Skip to content',
  'topbar.journal': 'Your personal training journal',
  'topbar.public': 'Train. Track. Progress.',
  'footer.motto': 'Progress is personal. Keep yours moving.',

  'notFound.title': 'Not found',
  'notFound.text': 'This page does not exist.',
  'notFound.back': 'Back to the overview',

  'auth.eyebrow': 'Built one session at a time',
  'auth.story1': 'Show up.',
  'auth.story2': 'Get stronger.',
  'auth.story3': 'Repeat.',
  'auth.storyText': 'One place for your training, nutrition and every small win along the way.',
  'auth.formEyebrow': 'Your next chapter',
  'login.title': 'Login',
  'login.heading': 'Welcome back',
  'login.intro': 'Pick up where you left off.',
  'login.remember': 'Remember me',
  'login.submit': 'Sign in',
  'login.submitting': 'Signing in…',
  'login.welcome': 'Welcome, {name}!',
  'settings.saved': 'Profile updated.',
} as const;
