import { Component, inject } from '@angular/core';
import { MatButton } from '@angular/material/button';
import { MatDialogActions, MatDialogContent, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthCredentials } from 'app/core/auth/auth-credentials';
import { NotificationService } from 'app/core/notifications/notification.service';
import { AuthDialogService } from 'app/features/authentication/auth-dialog.service';
import { GoogleLoginStore } from 'app/features/authentication/google-login/google-login.store';
import { GoogleSignInButton } from 'app/features/authentication/google-login/google-sign-in-button/google-sign-in-button';
import { UserLoginStore } from 'app/features/authentication/user-login/user-login.store';
import { AuthCredentialsForm } from 'app/shared/ui/auth-credentials-form/auth-credentials-form';

@Component({
  selector: 'app-user-login-dialog',
  imports: [
    MatButton,
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    TranslatePipe,
    AuthCredentialsForm,
    GoogleSignInButton,
  ],
  providers: [UserLoginStore, GoogleLoginStore],
  templateUrl: './user-login.dialog.html',
  styleUrl: './user-login.dialog.scss',
})
export class UserLoginDialog {
  private readonly dialogRef = inject(MatDialogRef<UserLoginDialog>);
  private readonly authDialogs = inject(AuthDialogService);
  private readonly notifications = inject(NotificationService);
  protected readonly store = inject(UserLoginStore);
  protected readonly googleStore = inject(GoogleLoginStore);

  protected isPending(): boolean {
    return this.store.pending() || this.googleStore.pending();
  }

  protected errorMessage(): string | null {
    return this.store.error() ?? this.googleStore.error();
  }

  protected async onSubmit(request: AuthCredentials): Promise<void> {
    const ok = await this.store.submit(request);
    if (!ok) return;

    this.notifications.success('auth.login.success');
    this.dialogRef.close(true);
  }

  protected async onGoogleCredential(idToken: string): Promise<void> {
    const ok = await this.googleStore.submit(idToken);
    if (!ok) return;

    this.notifications.success('auth.login.success');
    this.dialogRef.close(true);
  }

  protected openForgotPassword(): void {
    this.authDialogs.openForgotPassword();
  }

  protected openRegister(): void {
    this.authDialogs.openRegister();
  }
}
