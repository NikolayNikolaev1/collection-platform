import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { environment } from 'environments/environment';
import { PasswordForgotRequest } from 'app/core/api';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { runPendingAction } from 'app/core/http/pending-action';

@Injectable()
export class PasswordForgotStore {
  private readonly http = inject(HttpClient);
  private readonly translate = inject(TranslateService);

  readonly pending = signal(false);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);

  async submit(request: PasswordForgotRequest): Promise<boolean> {
    this.success.set(null);

    const completed = await runPendingAction({
      pending: this.pending,
      error: this.error,
      translate: this.translate,
      action: async () => {
        await firstValueFrom(this.http.post(`${environment.apiBaseUrl}${AUTH_API_ROUTES.passwordForgot}`, request));
        return true;
      },
    });
    if (completed === null) return false;

    this.success.set(this.translate.instant('auth.forgot.success'));
    return true;
  }
}
