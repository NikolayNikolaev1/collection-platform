import { Component, inject } from '@angular/core';
import { MatButton } from '@angular/material/button';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { AuthDialogService } from 'app/features/authentication/auth-dialog.service';

@Component({
  selector: 'app-home-page',
  imports: [MatButton, TranslatePipe],
  templateUrl: './home.page.html',
  styleUrl: './home.page.scss',
})
export class HomePage {
  private readonly authDialogs = inject(AuthDialogService);
  protected readonly session = inject(AuthSessionStore);

  protected openLogin(): void {
    this.authDialogs.openLogin();
  }

  protected openRegister(): void {
    this.authDialogs.openRegister();
  }
}
