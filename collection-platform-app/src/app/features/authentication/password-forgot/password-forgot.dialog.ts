import { Component, inject, signal } from '@angular/core';
import { FormField, FormRoot, email, form, required, submit } from '@angular/forms/signals';
import { MatButton } from '@angular/material/button';
import { MatDialogActions, MatDialogContent, MatDialogTitle } from '@angular/material/dialog';
import { MatError, MatFormField, MatLabel } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { TranslatePipe } from '@ngx-translate/core';

import { PasswordForgotRequest } from 'app/core/api';
import { AuthDialogService } from 'app/features/authentication/auth-dialog.service';
import { PasswordForgotStore } from 'app/features/authentication/password-forgot/password-forgot.store';

@Component({
  selector: 'app-password-forgot-dialog',
  imports: [
    FormField,
    FormRoot,
    MatButton,
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    MatError,
    MatFormField,
    MatInput,
    MatLabel,
    TranslatePipe,
  ],
  providers: [PasswordForgotStore],
  templateUrl: './password-forgot.dialog.html',
  styleUrl: './password-forgot.dialog.scss',
})
export class PasswordForgotDialog {
  private readonly authDialogs = inject(AuthDialogService);
  protected readonly store = inject(PasswordForgotStore);

  protected readonly model = signal<PasswordForgotRequest>({ email: '' });
  protected readonly forgotForm = form(this.model, (path) => {
    required(path.email);
    email(path.email);
  });

  protected async onSubmit(): Promise<void> {
    await submit(this.forgotForm, async () => {
      await this.store.submit(this.model());
    });
  }

  protected openLogin(): void {
    this.authDialogs.openLogin();
  }
}
