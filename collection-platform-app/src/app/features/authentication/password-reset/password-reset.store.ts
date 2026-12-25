import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { environment } from 'environments/environment';
import { PasswordResetRequest } from 'app/core/api';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { runPendingAction } from 'app/core/http/pending-action';

@Injectable()
export class PasswordResetStore {
  private readonly http = inject(HttpClient);
  private readonly session = inject(AuthSessionStore);
  private readonly translate = inject(TranslateService);

  readonly pending = signal(false);
  readonly error = signal<string | null>(null);

  async submit(request: PasswordResetRequest): Promise<boolean> {
    const completed = await runPendingAction({
      pending: this.pending,
      error: this.error,
      translate: this.translate,
      action: async () => {
        await firstValueFrom(this.http.post(`${environment.apiBaseUrl}${AUTH_API_ROUTES.passwordReset}`, request));
        return true;
      },
    });
    if (completed === null) return false;

    this.session.clear();
    return true;
  }
}
