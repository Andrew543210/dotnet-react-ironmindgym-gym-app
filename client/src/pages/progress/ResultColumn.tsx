import type { ReactNode } from 'react';
import type { ResultPair } from '../../api/types/progress';
import { useI18n } from '../../i18n/i18n';
import type { Measure } from './measures';

interface ResultColumnProps {
  title: string;
  fields: readonly [keyof ResultPair, keyof ResultPair];
  measures: [Measure, Measure];
  values: Record<keyof ResultPair, string> | undefined;
  disabled: boolean;
  onChange: (name: keyof ResultPair, text: string) => void;
  children?: ReactNode;
}

export function ResultColumn({ title, fields, measures, values, disabled, onChange, children }: ResultColumnProps) {
  const { t } = useI18n();

  const input = (name: keyof ResultPair, { label, placeholder, limits }: Measure) => (
    <div className="mb-3">
      <label className="form-label fw-bold" htmlFor={name}>{t(label)}</label>
      <input type="number" className="form-control" id={name} placeholder={placeholder ? t(placeholder) : `${limits.min}–${limits.max}`}
        {...limits} disabled={disabled} value={values?.[name] ?? ''} onChange={(e) => onChange(name, e.target.value)} />
    </div>
  );

  return (
    <div className="col-md-4">
      <fieldset className="card">
        <legend className="card-header h6 mb-0 text-uppercase">{title}</legend>
        <div className="card-body">
          {input(fields[0], measures[0])}
          {input(fields[1], measures[1])}
          {children}
        </div>
      </fieldset>
    </div>
  );
}
