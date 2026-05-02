// Every key needs a Ukrainian text in uk.ts; the compiler checks it.
export const en = {
  'common.exercise': 'Exercise',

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
} as const;
