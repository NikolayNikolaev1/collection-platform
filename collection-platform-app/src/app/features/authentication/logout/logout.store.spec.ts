import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { LogoutStore } from 'app/features/authentication/logout/logout.store';
import { createTokens } from 'app/testing/auth.testing';

describe('LogoutStore', () => {
  let store: LogoutStore;
  let httpMock: HttpTestingController;
  let session: AuthSessionStore;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    store = TestBed.inject(LogoutStore);
    httpMock = TestBed.inject(HttpTestingController);
    session = TestBed.inject(AuthSessionStore);
    session.setTokens(createTokens());
  });

  afterEach(() => httpMock.verify());

  it('calls logout and clears the session', async () => {
    const resultPromise = store.submit();
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.logout}`)
      .flush(null, { status: 204, statusText: 'No Content' });

    await resultPromise;
    expect(session.isAuthenticated()).toBe(false);
  });

  it('clears the session even if logout fails', async () => {
    const resultPromise = store.submit();
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.logout}`)
      .flush(null, { status: 500, statusText: 'Server Error' });

    await resultPromise;
    expect(session.isAuthenticated()).toBe(false);
  });
});
