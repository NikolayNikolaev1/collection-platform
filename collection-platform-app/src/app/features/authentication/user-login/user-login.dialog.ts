import { Component, inject } from '@angular/core';
import { MatButton } from '@angular/material/button';
import { MatDialogActions, MatDialogContent, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthCredentials } from 'app/core/auth/auth-credentials';
import { NotificationService } from 'app/core/notifications/notification.service';
import { AuthDialogService } from 'app/features/authentication/auth-dialog.service';
import { UserLoginStore } from 'app/features/authentication/user-login/user-login.store';
import { AuthCredentialsForm } from 'app/shared/ui/auth-credentials-form/auth-credentials-form';

@Component({
  selector: 'app-user-login-dialog',
  imports: [MatButton, MatDialogActions, MatDialogContent, MatDialogTitle, TranslatePipe, AuthCredentialsForm],
  providers: [UserLoginStore],
  templateUrl: './user-login.dialog.html',
  styleUrl: './user-login.dialog.scss',
})
export class UserLoginDialog {
  private readonly dialogRef = inject(MatDialogRef<UserLoginDialog>);
  private readonly authDialogs = inject(AuthDialogService);
  private readonly notifications = inject(NotificationService);
  protected readonly store = inject(UserLoginStore);

  protected async onSubmit(request: AuthCredentials): Promise<void> {
    const ok = await this.store.submit(request);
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
