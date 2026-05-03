// Each formatter is built once per locale and options: tables format hundreds of cells per render.
function reused<T, O>(create: (locale: string, options: O) => T): (locale: string, options: O) => T {
  const made = new Map<string, T>();
  return (locale, options) => {
    const key = `${locale} ${JSON.stringify(options)}`;
    const ready = made.get(key);
    if (ready !== undefined) return ready;
    const value = create(locale, options);
    made.set(key, value);
    return value;
  };
}
export const numberFormat = reused((locale, options: Intl.NumberFormatOptions) => new Intl.NumberFormat(locale, options));

export function deviceTimeZone(): string {
  try {
    return Intl.DateTimeFormat().resolvedOptions().timeZone || '';
  } catch {
    return '';
  }
}
