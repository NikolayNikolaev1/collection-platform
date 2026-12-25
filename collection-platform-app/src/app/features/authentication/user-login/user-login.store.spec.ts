import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { UserLoginStore } from 'app/features/authentication/user-login/user-login.store';
import { createTokens } from 'app/testing/auth.testing';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('UserLoginStore', () => {
  let store: UserLoginStore;
  let httpMock: HttpTestingController;
  let session: AuthSessionStore;
  let translate: TranslateService;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [UserLoginStore, provideHttpClient(), provideHttpClientTesting(), provideTranslateTesting()],
    });
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
    store = TestBed.inject(UserLoginStore);
    httpMock = TestBed.inject(HttpTestingController);
    session = TestBed.inject(AuthSessionStore);
  });

  afterEach(() => httpMock.verify());

  it('stores tokens after a successful login', async () => {
    const tokens = createTokens();
    const resultPromise = store.submit({ email: 'ada@example.com', password: 'Password1!' });

    httpMock.expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.login}`).flush(tokens);
    await expect(resultPromise).resolves.toBe(true);
    expect(session.isAuthenticated()).toBe(true);
    expect(store.error()).toBeNull();
    expect(store.pending()).toBe(false);
  });

  it('maps 401 to a credentials error', async () => {
    const resultPromise = store.submit({ email: 'ada@example.com', password: 'wrong' });
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.login}`)
      .flush(null, { status: 401, statusText: 'Unauthorized' });

    await expect(resultPromise).resolves.toBe(false);
    expect(store.error()).toBe(translate.instant('errors.invalidCredentials'));
    expect(store.pending()).toBe(false);
  });
});
