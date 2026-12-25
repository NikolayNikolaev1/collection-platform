import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { authInterceptor } from 'app/core/auth/auth.interceptor';
import { createTokens } from 'app/testing/auth.testing';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let session: AuthSessionStore;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([authInterceptor])), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    session = TestBed.inject(AuthSessionStore);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('attaches the bearer token to authenticated API requests', () => {
    const tokens = createTokens();
    session.setTokens(tokens);

    http.post(`${environment.apiBaseUrl}${AUTH_API_ROUTES.logout}`, {}).subscribe();

    const request = httpMock.expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.logout}`);
    expect(request.request.headers.get('Authorization')).toBe(`Bearer ${tokens.accessToken}`);
    request.flush(null);
  });

  it('refreshes the session after a 401 and retries the original request', () => {
    const tokens = createTokens();
    session.setTokens(tokens);
    const refreshed = { ...tokens, accessToken: 'new-access', refreshToken: 'new-refresh' };

    let completed = false;
    http.post(`${environment.apiBaseUrl}/api/collections`, {}).subscribe(() => {
      completed = true;
    });

    httpMock
      .expectOne(`${environment.apiBaseUrl}/api/collections`)
      .flush(null, { status: 401, statusText: 'Unauthorized' });

    const refresh = httpMock.expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.refresh}`);
    expect(refresh.request.body).toEqual({ refreshToken: tokens.refreshToken });
    refresh.flush(refreshed);

    const retry = httpMock.expectOne(`${environment.apiBaseUrl}/api/collections`);
    expect(retry.request.headers.get('Authorization')).toBe('Bearer new-access');
    retry.flush({});

    expect(completed).toBe(true);
    expect(session.refreshToken()).toBe('new-refresh');
  });

  it('shares one refresh call across concurrent 401 responses', () => {
    session.setTokens(createTokens());

    http.get(`${environment.apiBaseUrl}/api/one`).subscribe();
    http.get(`${environment.apiBaseUrl}/api/two`).subscribe();

    httpMock.expectOne(`${environment.apiBaseUrl}/api/one`).flush(null, { status: 401, statusText: 'Unauthorized' });
    httpMock.expectOne(`${environment.apiBaseUrl}/api/two`).flush(null, { status: 401, statusText: 'Unauthorized' });

    const refreshCalls = httpMock.match(`${environment.apiBaseUrl}${AUTH_API_ROUTES.refresh}`);
    expect(refreshCalls.length).toBe(1);
    refreshCalls[0].flush(createTokens());

    httpMock.expectOne(`${environment.apiBaseUrl}/api/one`).flush({});
    httpMock.expectOne(`${environment.apiBaseUrl}/api/two`).flush({});
  });

  it('clears the session when refresh fails', () => {
    session.setTokens(createTokens());

    http.get(`${environment.apiBaseUrl}/api/secure`).subscribe({ error: () => undefined });
    httpMock.expectOne(`${environment.apiBaseUrl}/api/secure`).flush(null, { status: 401, statusText: 'Unauthorized' });
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.refresh}`)
      .flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(session.isAuthenticated()).toBe(false);
  });
});
