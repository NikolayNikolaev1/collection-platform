import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { AuthSessionStore } from 'app/core/auth/auth-session.store';

@Injectable({ providedIn: 'root' })
export class LogoutStore {
  private readonly http = inject(HttpClient);
  private readonly session = inject(AuthSessionStore);

  async submit(): Promise<void> {
    try {
      if (this.session.accessToken() === null) return;

      await firstValueFrom(this.http.post(`${environment.apiBaseUrl}${AUTH_API_ROUTES.logout}`, {})).catch(
        () => undefined,
      );
    } finally {
      this.session.clear();
    }
  }
}
