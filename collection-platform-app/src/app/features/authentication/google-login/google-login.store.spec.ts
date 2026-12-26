import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { GoogleLoginStore } from 'app/features/authentication/google-login/google-login.store';
import { createTokens } from 'app/testing/auth.testing';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('GoogleLoginStore', () => {
  let store: GoogleLoginStore;
  let httpMock: HttpTestingController;
  let session: AuthSessionStore;
  let translate: TranslateService;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [GoogleLoginStore, provideHttpClient(), provideHttpClientTesting(), provideTranslateTesting()],
    });
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
    store = TestBed.inject(GoogleLoginStore);
    httpMock = TestBed.inject(HttpTestingController);
    session = TestBed.inject(AuthSessionStore);
  });

  afterEach(() => httpMock.verify());

  it('stores tokens after a successful Google login', async () => {
    const tokens = createTokens();
    const resultPromise = store.submit('google-id-token');

    const request = httpMock.expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.googleLogin}`);
    expect(request.request.body).toEqual({ idToken: 'google-id-token' });
    request.flush(tokens);

    await expect(resultPromise).resolves.toBe(true);
    expect(session.isAuthenticated()).toBe(true);
    expect(store.error()).toBeNull();
    expect(store.pending()).toBe(false);
  });

  it('maps 401 to a Google sign-in error', async () => {
    const resultPromise = store.submit('invalid-google-id-token');
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.googleLogin}`)
      .flush(null, { status: 401, statusText: 'Unauthorized' });

    await expect(resultPromise).resolves.toBe(false);
    expect(store.error()).toBe(translate.instant('errors.googleSignInFailed'));
    expect(store.pending()).toBe(false);
  });
});
