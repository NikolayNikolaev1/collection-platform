import { Injectable, computed, signal } from '@angular/core';

import { AuthTokensResponse } from 'app/core/api';

const SESSION_STORAGE_KEY = 'collection-platform.auth.tokens';

@Injectable({ providedIn: 'root' })
export class AuthSessionStore {
  private readonly tokensState = signal<AuthTokensResponse | null>(this.readStoredTokens());

  readonly tokens = this.tokensState.asReadonly();
  readonly isAuthenticated = computed(() => this.tokensState() !== null);
  readonly email = computed(() => this.readEmailClaim(this.tokensState()?.accessToken ?? null));
  readonly accessToken = computed(() => this.tokensState()?.accessToken ?? null);
  readonly refreshToken = computed(() => this.tokensState()?.refreshToken ?? null);

  setTokens(tokens: AuthTokensResponse): void {
    this.tokensState.set(tokens);
    sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(tokens));
  }

  clear(): void {
    this.tokensState.set(null);
    sessionStorage.removeItem(SESSION_STORAGE_KEY);
  }

  private readStoredTokens(): AuthTokensResponse | null {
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

  private readEmailClaim(accessToken: string | null): string | null {
    if (accessToken === null) return null;

    const payload = this.decodeJwtPayload(accessToken);
    if (payload === null) return null;

    const email = payload['email'];
    return typeof email === 'string' && email.length > 0 ? email : null;
  }

  private decodeJwtPayload(token: string): Record<string, unknown> | null {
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
}
