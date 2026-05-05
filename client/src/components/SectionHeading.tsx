import { Link } from 'react-router';
import { Glyph } from './ui';

export function SectionHeading({ title, to, link }: { title: string; to: string; link: string }) {
  return (
    <div className="section-heading">
      <h2 className="h4">{title}</h2>
      <Link className="small text-muted" to={to}>{link} <Glyph>↗</Glyph></Link>
    </div>
  );
}
