import { vi } from 'vitest';
import { translateText, type Text, type Translate } from '../i18n/i18n';

export function respond(status: number, body?: unknown) {
  return new Response(body === undefined ? null : JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } });
}

export interface ApiCall {
  method: string;
  url: string;
  body: unknown;
  headers: Record<string, string>;
}

type Answer = Response | object | null;
type Later = () => Answer | Promise<Answer>;
type Reply = Answer | Later;

function isLater(reply: Reply): reply is Later {
  return typeof reply === 'function';
}

export const unmocked: string[] = [];

// A plain value answers 200 with JSON, null 204, and a function may answer later; a request without a route
// gets a 404 and fails the test once it ends.
export function mockApi(routes: Record<string, Reply>) {
  const calls: ApiCall[] = [];
  vi.stubGlobal('fetch', vi.fn(async (url: string, init: RequestInit = {}) => {
    if (url === '/api/session/csrf') return respond(200, { token: 'token' });
    const method = init.method ?? 'GET';
    const body = typeof init.body === 'string' ? JSON.parse(init.body) as unknown : undefined;
    calls.push({ method, url, body, headers: (init.headers ?? {}) as Record<string, string> });
    const route = routes[`${method} ${url}`];
    if (route === undefined) {
      unmocked.push(`${method} ${url}`);
      return respond(404);
    }
    const reply = isLater(route) ? await route() : route;
    if (reply instanceof Response) return reply;
    return reply === null ? respond(204) : respond(200, reply);
  }));
  return calls;
}

// An answer that waits until the test lets it go.
export function held<T>(body: T) {
  let release = () => {};
  const reply = new Promise<T>((resolve) => {
    release = () => resolve(body);
  });
  return { reply: () => reply, release: () => release() };
}

export const translate: Translate = (key, ...params) => translateText({ key, params: params[0] } as Text);
