import { errorMessages } from '../api/client';

export function ErrorAlert({ error }: { error: unknown }) {
  if (!error) return null;
  const messages = errorMessages(error);
  return (
    <div className="alert alert-danger" role="alert">
      {messages.length === 1 ? messages[0] : (
        <ul className="mb-0">
          {messages.map((message) => <li key={message}>{message}</li>)}
        </ul>
      )}
    </div>
  );
}
