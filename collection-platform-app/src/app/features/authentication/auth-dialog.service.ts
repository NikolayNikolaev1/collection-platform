import { Injectable, inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';

const DIALOG_WIDTH = '420px';

@Injectable({ providedIn: 'root' })
export class AuthDialogService {
  private readonly dialog = inject(MatDialog);

  async openLogin(): Promise<void> {
    this.dialog.closeAll();
    const { UserLoginDialog } = await import('app/features/authentication/user-login/user-login.dialog');
    this.dialog.open(UserLoginDialog, { width: DIALOG_WIDTH, autoFocus: 'dialog' });
  }

  async openRegister(): Promise<void> {
    this.dialog.closeAll();
    const { UserRegisterDialog } = await import('app/features/authentication/user-register/user-register.dialog');
    this.dialog.open(UserRegisterDialog, { width: DIALOG_WIDTH, autoFocus: 'dialog' });
  }

  async openForgotPassword(): Promise<void> {
    this.dialog.closeAll();
    const { PasswordForgotDialog } = await import('app/features/authentication/password-forgot/password-forgot.dialog');
    this.dialog.open(PasswordForgotDialog, { width: DIALOG_WIDTH, autoFocus: 'dialog' });
  }
}
