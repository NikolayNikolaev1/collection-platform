import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { UserRegisterStore } from 'app/features/authentication/user-register/user-register.store';
import { createTokens } from 'app/testing/auth.testing';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('UserRegisterStore', () => {
  let store: UserRegisterStore;
  let httpMock: HttpTestingController;
  let session: AuthSessionStore;
  let translate: TranslateService;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [UserRegisterStore, provideHttpClient(), provideHttpClientTesting(), provideTranslateTesting()],
    });
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
    store = TestBed.inject(UserRegisterStore);
    httpMock = TestBed.inject(HttpTestingController);
    session = TestBed.inject(AuthSessionStore);
  });

  afterEach(() => httpMock.verify());

  it('stores tokens after a successful registration', async () => {
    const resultPromise = store.submit({ email: 'ada@example.com', password: 'Password1!' });
    httpMock.expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.register}`).flush(createTokens());

    await expect(resultPromise).resolves.toBe(true);
    expect(session.isAuthenticated()).toBe(true);
    expect(store.error()).toBeNull();
    expect(store.pending()).toBe(false);
  });

  it('maps 409 to the email already in use message', async () => {
    const resultPromise = store.submit({ email: 'ada@example.com', password: 'Password1!' });
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.register}`)
      .flush(null, { status: 409, statusText: 'Conflict' });

    await expect(resultPromise).resolves.toBe(false);
    expect(store.error()).toBe(translate.instant('errors.emailAlreadyInUse'));
    expect(store.pending()).toBe(false);
  });
});
