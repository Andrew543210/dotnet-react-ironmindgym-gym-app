import type { ComponentProps } from 'react';

interface Labelled {
  id: string;
  label: string;
  column?: string;
}

interface FieldProps extends ComponentProps<'input'>, Labelled {
  id: string;
  hint?: string;
}

export function Field({ id, label, column = 'col-12', hint, 'aria-describedby': describedBy, ...input }: FieldProps) {
  const hintId = `${id}Hint`;
  return (
    <div className={column}>
      <label htmlFor={id} className="form-label">{label}</label>
      <input {...input} id={id} className="form-control" aria-describedby={hint ? hintId : describedBy} />
      {hint && <div id={hintId} className="form-text">{hint}</div>}
    </div>
  );
}

// A field with a fractional step opens the keyboard with a decimal point on a phone.
export function NumberField({ step = 1, ...field }: FieldProps) {
  return <Field {...field} type="number" step={step} inputMode={step === 1 ? 'numeric' : 'decimal'} />;
}

interface SelectFieldProps extends ComponentProps<'select'>, Labelled {
  id: string;
}

export function SelectField({ id, label, column = 'col-12', children, ...select }: SelectFieldProps) {
  return (
    <div className={column}>
      <label htmlFor={id} className="form-label">{label}</label>
      <select {...select} id={id} className="form-select">{children}</select>
    </div>
  );
}
