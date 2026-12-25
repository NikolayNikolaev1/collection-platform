import { Component, input, output, signal } from '@angular/core';
import { FormField, FormRoot, email, form, minLength, required, submit } from '@angular/forms/signals';
import { MatButton } from '@angular/material/button';
import { MatError, MatFormField, MatLabel } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthCredentials } from 'app/core/auth/auth-credentials';

@Component({
  selector: 'app-auth-credentials-form',
  imports: [FormField, FormRoot, MatButton, MatError, MatFormField, MatInput, MatLabel, TranslatePipe],
  templateUrl: './auth-credentials-form.html',
  styleUrl: './auth-credentials-form.scss',
})
export class AuthCredentialsForm {
  readonly pending = input(false);
  readonly submitLabelKey = input('auth.login.submit');
  readonly requireMinPassword = input(false);
  readonly submitted = output<AuthCredentials>();

  protected readonly model = signal<AuthCredentials>({ email: '', password: '' });
  protected readonly credentialsForm = form(this.model, (path) => {
    required(path.email);
    email(path.email);
    required(path.password);
    minLength(path.password, 8, { when: () => this.requireMinPassword() });
  });

  protected async onSubmit(): Promise<void> {
    await submit(this.credentialsForm, async () => {
      this.submitted.emit(this.model());
    });
  }
}
