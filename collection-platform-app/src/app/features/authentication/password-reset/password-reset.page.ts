import { Component, inject, signal } from '@angular/core';
import { FormField, FormRoot, form, minLength, required, submit } from '@angular/forms/signals';
import { MatButton } from '@angular/material/button';
import { MatError, MatFormField, MatLabel } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { PasswordResetRequest } from 'app/core/api';
import { NotificationService } from 'app/core/notifications/notification.service';
import { PasswordResetStore } from 'app/features/authentication/password-reset/password-reset.store';

@Component({
  selector: 'app-password-reset-page',
  imports: [FormField, FormRoot, MatButton, MatError, MatFormField, MatInput, MatLabel, RouterLink, TranslatePipe],
  providers: [PasswordResetStore],
  templateUrl: './password-reset.page.html',
  styleUrl: './password-reset.page.scss',
})
export class PasswordResetPage {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly notifications = inject(NotificationService);
  protected readonly store = inject(PasswordResetStore);

  protected readonly missingParams = signal(false);
  protected readonly model = signal({ newPassword: '' });
  protected readonly resetForm = form(this.model, (path) => {
    required(path.newPassword);
    minLength(path.newPassword, 8);
  });

  private readonly email = this.route.snapshot.queryParamMap.get('email') ?? '';
  private readonly token = this.route.snapshot.queryParamMap.get('token') ?? '';

  constructor() {
    this.missingParams.set(this.email.length === 0 || this.token.length === 0);
  }

  protected async onSubmit(): Promise<void> {
    if (this.missingParams()) {
      return;
    }

    await submit(this.resetForm, async () => {
      const request: PasswordResetRequest = {
        email: this.email,
        token: this.token,
        newPassword: this.model().newPassword,
      };

      const ok = await this.store.submit(request);
      if (!ok) return;

      this.notifications.success('auth.reset.success');
      await this.router.navigateByUrl('/');
    });
  }
}
