import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { environment } from 'environments/environment';
import { AuthTokensResponse, GoogleLoginRequest } from 'app/core/api';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { runPendingAction } from 'app/core/http/pending-action';
import { mapHttpError } from 'app/core/http/problem-details';

@Injectable()
export class GoogleLoginStore {
  private readonly http = inject(HttpClient);
  private readonly session = inject(AuthSessionStore);
  private readonly translate = inject(TranslateService);

  readonly pending = signal(false);
  readonly error = signal<string | null>(null);

  async submit(idToken: string): Promise<boolean> {
    const request: GoogleLoginRequest = { idToken };
    const tokens = await runPendingAction({
      pending: this.pending,
      error: this.error,
      translate: this.translate,
      mapError: (error) => this.toMessage(error),
      action: () =>
        firstValueFrom(
          this.http.post<AuthTokensResponse>(`${environment.apiBaseUrl}${AUTH_API_ROUTES.googleLogin}`, request),
        ),
    });
    if (tokens === null) return false;

    this.session.setTokens(tokens);
    return true;
  }

  private toMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 401) {
      return this.translate.instant('errors.googleSignInFailed');
    }

    return mapHttpError(error, this.translate);
  }
}
