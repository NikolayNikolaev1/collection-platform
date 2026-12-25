import { Component, inject } from '@angular/core';
import { MatButton } from '@angular/material/button';
import { MatDialogActions, MatDialogContent, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthCredentials } from 'app/core/auth/auth-credentials';
import { NotificationService } from 'app/core/notifications/notification.service';
import { AuthDialogService } from 'app/features/authentication/auth-dialog.service';
import { UserRegisterStore } from 'app/features/authentication/user-register/user-register.store';
import { AuthCredentialsForm } from 'app/shared/ui/auth-credentials-form/auth-credentials-form';

@Component({
  selector: 'app-user-register-dialog',
  imports: [MatButton, MatDialogActions, MatDialogContent, MatDialogTitle, TranslatePipe, AuthCredentialsForm],
  providers: [UserRegisterStore],
  templateUrl: './user-register.dialog.html',
  styleUrl: './user-register.dialog.scss',
})
export class UserRegisterDialog {
  private readonly dialogRef = inject(MatDialogRef<UserRegisterDialog>);
  private readonly authDialogs = inject(AuthDialogService);
  private readonly notifications = inject(NotificationService);
  protected readonly store = inject(UserRegisterStore);

  protected async onSubmit(request: AuthCredentials): Promise<void> {
    const ok = await this.store.submit(request);
    if (!ok) return;

    this.notifications.success('auth.register.success');
    this.dialogRef.close(true);
  }

  protected openLogin(): void {
    this.authDialogs.openLogin();
  }
}
