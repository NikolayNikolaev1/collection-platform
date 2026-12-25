import { TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';

import { AuthDialogService } from 'app/features/authentication/auth-dialog.service';
import { PasswordForgotDialog } from 'app/features/authentication/password-forgot/password-forgot.dialog';
import { UserLoginDialog } from 'app/features/authentication/user-login/user-login.dialog';
import { UserRegisterDialog } from 'app/features/authentication/user-register/user-register.dialog';
import { provideTranslateTesting } from 'app/testing/translate.testing';

describe('AuthDialogService', () => {
  let service: AuthDialogService;
  let dialog: { closeAll: ReturnType<typeof vi.fn>; open: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    dialog = {
      closeAll: vi.fn(),
      open: vi.fn(),
    };

    TestBed.configureTestingModule({
      providers: [provideTranslateTesting(), { provide: MatDialog, useValue: dialog }],
    });
    service = TestBed.inject(AuthDialogService);
  });

  it('closes any open dialog before opening login', async () => {
    await service.openLogin();
    expect(dialog.closeAll).toHaveBeenCalled();
    expect(dialog.open).toHaveBeenCalledWith(UserLoginDialog, expect.objectContaining({ width: '420px' }));
  });

  it('switches from login to forgot password', async () => {
    await service.openLogin();
    await service.openForgotPassword();

    expect(dialog.closeAll).toHaveBeenCalledTimes(2);
    expect(dialog.open).toHaveBeenLastCalledWith(PasswordForgotDialog, expect.objectContaining({ width: '420px' }));
  });

  it('switches from login to register', async () => {
    await service.openLogin();
    await service.openRegister();

    expect(dialog.open).toHaveBeenLastCalledWith(UserRegisterDialog, expect.objectContaining({ width: '420px' }));
  });
});
