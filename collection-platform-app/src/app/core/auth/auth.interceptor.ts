import { HttpClient, HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable, catchError, finalize, shareReplay, switchMap, tap, throwError } from 'rxjs';

import { environment } from 'environments/environment';
import { AuthTokensResponse, TokenRefreshRequest } from 'app/core/api';
import { ANONYMOUS_AUTH_PATHS, AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';

let refreshInFlight: Observable<AuthTokensResponse> | null = null;

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const session = inject(AuthSessionStore);
  const http = inject(HttpClient);

  if (!isApiRequest(req.url)) return next(req);

  const isAnonymous = isAnonymousAuthRequest(req.url);
  const accessToken = session.accessToken();
  const authorizedReq =
    !isAnonymous && accessToken !== null ? req.clone({ setHeaders: { Authorization: `Bearer ${accessToken}` } }) : req;

  return next(authorizedReq).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || error.status !== 401 || isAnonymous) {
        return throwError(() => error);
      }

      const refreshToken = session.refreshToken();
      if (refreshToken === null) {
        session.clear();
        return throwError(() => error);
      }

      return refreshSession(http, session, refreshToken).pipe(
        switchMap((tokens) => next(req.clone({ setHeaders: { Authorization: `Bearer ${tokens.accessToken}` } }))),
        catchError((refreshError: unknown) => {
          session.clear();
          return throwError(() => refreshError);
        }),
      );
    }),
  );
};

function refreshSession(
  http: HttpClient,
  session: AuthSessionStore,
  refreshToken: string,
): Observable<AuthTokensResponse> {
  if (refreshInFlight === null) {
    const body: TokenRefreshRequest = { refreshToken };
    refreshInFlight = http.post<AuthTokensResponse>(`${environment.apiBaseUrl}${AUTH_API_ROUTES.refresh}`, body).pipe(
      tap((tokens) => session.setTokens(tokens)),
      finalize(() => {
        refreshInFlight = null;
      }),
      shareReplay(1),
    );
  }

  return refreshInFlight;
}

function isApiRequest(url: string): boolean {
  return url.startsWith(environment.apiBaseUrl);
}

function isAnonymousAuthRequest(url: string): boolean {
  return ANONYMOUS_AUTH_PATHS.some((path) => url.startsWith(`${environment.apiBaseUrl}${path}`));
}
