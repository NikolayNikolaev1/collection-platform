import { Injectable, computed, signal } from '@angular/core';

import { AuthTokensResponse } from 'app/core/api';
import {
  clearStoredTokens,
  readEmailClaim,
  readStoredTokens,
  writeStoredTokens,
} from 'app/core/auth/auth-session.util';

@Injectable({ providedIn: 'root' })
export class AuthSessionStore {
  private readonly tokensState = signal<AuthTokensResponse | null>(readStoredTokens());

  readonly tokens = this.tokensState.asReadonly();
  readonly isAuthenticated = computed(() => this.tokensState() !== null);
  readonly email = computed(() => readEmailClaim(this.tokensState()?.accessToken ?? null));
  readonly accessToken = computed(() => this.tokensState()?.accessToken ?? null);
  readonly refreshToken = computed(() => this.tokensState()?.refreshToken ?? null);

  setTokens(tokens: AuthTokensResponse): void {
    this.tokensState.set(tokens);
    writeStoredTokens(tokens);
  }

  clear(): void {
    this.tokensState.set(null);
    clearStoredTokens();
  }
}
