import { Component, inject } from '@angular/core';
import { MatButton } from '@angular/material/button';
import { MatToolbar } from '@angular/material/toolbar';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { AppLanguage, LanguageStore } from 'app/core/i18n/language.store';
import { NotificationService } from 'app/core/notifications/notification.service';
import { AuthDialogService } from 'app/features/authentication/auth-dialog.service';
import { LogoutStore } from 'app/features/authentication/logout/logout.store';

@Component({
  selector: 'app-navbar',
  imports: [MatButton, MatToolbar, RouterLink, TranslatePipe],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss',
})
export class Navbar {
  private readonly authDialogs = inject(AuthDialogService);
  private readonly languageStore = inject(LanguageStore);
  private readonly logoutStore = inject(LogoutStore);
  private readonly notifications = inject(NotificationService);

  protected readonly session = inject(AuthSessionStore);
  protected readonly language = this.languageStore.currentLang;

  protected openLogin(): void {
    this.authDialogs.openLogin();
  }

  protected openRegister(): void {
    this.authDialogs.openRegister();
  }

  protected async logout(): Promise<void> {
    await this.logoutStore.submit();
    this.notifications.success('auth.logout.success');
  }

  protected changeLanguage(language: AppLanguage): void {
    void this.languageStore.use(language);
  }
}
