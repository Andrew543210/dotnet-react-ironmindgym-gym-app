import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { athlete, mockApi, renderPage, respond, sessionContext } from '../../test/harness';
import { LoginPage } from './LoginPage';

describe('login', () => {
  it('shows why the last session ended and the server’s answer to a wrong password', async () => {
    const calls = mockApi({
      'POST /api/session/login': () => new Response(JSON.stringify({ title: 'Invalid email or password.' }),
        { status: 400, headers: { 'Content-Type': 'application/problem+json' } }),
    });
    renderPage('/login', <LoginPage />, undefined, sessionContext(null, { endedBy: 'expired' }));
    const user = userEvent.setup();

    expect(screen.getByRole('status')).toHaveTextContent('Your session has ended. Sign in again.');
    await user.type(screen.getByLabelText('Email'), 'athlete@example.com');
    await user.type(screen.getByLabelText('Password'), 'wrong-password');
    await user.click(screen.getByLabelText('Remember me'));
    await user.click(screen.getByRole('button', { name: 'Sign in' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Invalid email or password.');
    expect(screen.getByRole('heading', { level: 1 })).toHaveTextContent('Welcome back');
    expect(screen.queryByRole('status')).not.toBeInTheDocument();
    expect(calls[0]?.body).toEqual({ email: 'athlete@example.com', password: 'wrong-password', rememberMe: true });
  });

  it('sends a signed-in athlete who has not finished the setup to it', () => {
    renderPage('/login', <LoginPage />, undefined, sessionContext({ ...athlete, setupComplete: false }));

    expect(screen.getByTestId('location')).toHaveTextContent('/setup');
  });

  it('warns when too many attempts were made', async () => {
    mockApi({ 'POST /api/session/login': () => respond(429) });
    renderPage('/login', <LoginPage />, undefined, sessionContext(null));
    const user = userEvent.setup();

    await user.type(screen.getByLabelText('Email'), 'athlete@example.com');
    await user.type(screen.getByLabelText('Password'), 'TrainingPassword123!');
    await user.click(screen.getByRole('button', { name: 'Sign in' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Too many attempts. Wait a minute and try again.');
  });
});
