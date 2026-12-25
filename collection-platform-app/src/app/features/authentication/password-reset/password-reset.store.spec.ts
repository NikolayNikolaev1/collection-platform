import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { PasswordResetStore } from 'app/features/authentication/password-reset/password-reset.store';
import { createTokens } from 'app/testing/auth.testing';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('PasswordResetStore', () => {
  let store: PasswordResetStore;
  let httpMock: HttpTestingController;
  let session: AuthSessionStore;
  let translate: TranslateService;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [PasswordResetStore, provideHttpClient(), provideHttpClientTesting(), provideTranslateTesting()],
    });
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
    store = TestBed.inject(PasswordResetStore);
    httpMock = TestBed.inject(HttpTestingController);
    session = TestBed.inject(AuthSessionStore);
    session.setTokens(createTokens());
  });

  afterEach(() => httpMock.verify());

  it('clears the session after a successful reset', async () => {
    const resultPromise = store.submit({
      email: 'ada@example.com',
      token: 'reset-token',
      newPassword: 'NewPassword1!',
    });
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.passwordReset}`)
      .flush(null, { status: 204, statusText: 'No Content' });

    await expect(resultPromise).resolves.toBe(true);
    expect(session.isAuthenticated()).toBe(false);
    expect(store.error()).toBeNull();
    expect(store.pending()).toBe(false);
  });

  it('keeps the session and maps errors after a failed reset', async () => {
    const resultPromise = store.submit({
      email: 'ada@example.com',
      token: 'bad-token',
      newPassword: 'NewPassword1!',
    });
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.passwordReset}`)
      .flush({ errors: { Token: ['Invalid token.'] } }, { status: 400, statusText: 'Bad Request' });

    await expect(resultPromise).resolves.toBe(false);
    expect(session.isAuthenticated()).toBe(true);
    expect(store.error()).toBe('Invalid token.');
    expect(store.pending()).toBe(false);
  });
});
