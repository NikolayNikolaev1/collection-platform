import { TestBed } from '@angular/core/testing';

import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { createTokens } from 'app/testing/auth.testing';

describe('AuthSessionStore', () => {
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({});
  });

  it('starts signed out when sessionStorage is empty', () => {
    const store = TestBed.inject(AuthSessionStore);
    expect(store.isAuthenticated()).toBe(false);
    expect(store.email()).toBeNull();
  });

  it('persists tokens in sessionStorage and exposes the email claim', () => {
    const store = TestBed.inject(AuthSessionStore);
    const tokens = createTokens('ada@example.com');

    store.setTokens(tokens);

    expect(store.isAuthenticated()).toBe(true);
    expect(store.email()).toBe('ada@example.com');
    expect(JSON.parse(sessionStorage.getItem('collection-platform.auth.tokens') ?? '{}')).toEqual(tokens);
  });

  it('restores tokens from sessionStorage', () => {
    sessionStorage.setItem('collection-platform.auth.tokens', JSON.stringify(createTokens('grace@example.com')));

    const store = TestBed.inject(AuthSessionStore);

    expect(store.isAuthenticated()).toBe(true);
    expect(store.email()).toBe('grace@example.com');
  });

  it('clears session state', () => {
    const store = TestBed.inject(AuthSessionStore);
    store.setTokens(createTokens());
    store.clear();

    expect(store.isAuthenticated()).toBe(false);
    expect(sessionStorage.getItem('collection-platform.auth.tokens')).toBeNull();
  });
});
