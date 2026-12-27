import { AuthTokensResponse } from 'app/core/api';

export const SESSION_STORAGE_KEY = 'collection-platform.auth.tokens';

export function readStoredTokens(): AuthTokensResponse | null {
  const raw = sessionStorage.getItem(SESSION_STORAGE_KEY);
  if (raw === null) return null;

  try {
    const parsed = JSON.parse(raw) as AuthTokensResponse;
    if (typeof parsed.accessToken !== 'string' || parsed.accessToken.length === 0) return null;
    if (typeof parsed.refreshToken !== 'string' || parsed.refreshToken.length === 0) return null;
    return parsed;
  } catch {
    sessionStorage.removeItem(SESSION_STORAGE_KEY);
    return null;
  }
}

export function writeStoredTokens(tokens: AuthTokensResponse): void {
  sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(tokens));
}

export function clearStoredTokens(): void {
  sessionStorage.removeItem(SESSION_STORAGE_KEY);
}

export function readEmailClaim(accessToken: string | null): string | null {
  if (accessToken === null) return null;

  const payload = decodeJwtPayload(accessToken);
  if (payload === null) return null;

  const email = payload['email'];
  return typeof email === 'string' && email.length > 0 ? email : null;
}

export function decodeJwtPayload(token: string): Record<string, unknown> | null {
  const parts = token.split('.');
  if (parts.length < 2) return null;

  try {
    const normalized = parts[1].replace(/-/g, '+').replace(/_/g, '/');
    const padded = normalized.padEnd(Math.ceil(normalized.length / 4) * 4, '=');
    return JSON.parse(atob(padded)) as Record<string, unknown>;
  } catch {
    return null;
  }
}
