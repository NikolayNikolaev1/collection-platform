import { AfterViewInit, Component, ElementRef, effect, inject, input, output, signal, viewChild } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

import { environment } from 'environments/environment';
import { AppLanguage, LanguageStore } from 'app/core/i18n/language.store';
import 'app/features/authentication/google-login/google-identity.types';
import { loadGoogleIdentityServices } from 'app/features/authentication/google-login/google-identity.util';

@Component({
  selector: 'app-google-sign-in-button',
  imports: [TranslatePipe],
  templateUrl: './google-sign-in-button.html',
  styleUrl: './google-sign-in-button.scss',
})
export class GoogleSignInButton implements AfterViewInit {
  readonly pending = input(false);
  readonly credential = output<string>();

  protected readonly unavailable = signal(false);
  private readonly languageStore = inject(LanguageStore);
  private readonly buttonHost = viewChild.required<ElementRef<HTMLElement>>('buttonHost');
  private viewReady = false;

  constructor() {
    effect(() => {
      const locale = this.languageStore.currentLang();
      if (!this.viewReady) return;
      void this.renderGoogleButton(locale);
    });
  }

  async ngAfterViewInit(): Promise<void> {
    this.viewReady = true;
    await this.renderGoogleButton(this.languageStore.currentLang());
  }

  private async renderGoogleButton(locale: AppLanguage): Promise<void> {
    if (environment.googleClientId.length === 0) {
      this.unavailable.set(true);
      return;
    }

    try {
      await loadGoogleIdentityServices(locale);
      const googleAccounts = window.google?.accounts.id;
      if (googleAccounts === undefined) {
        this.unavailable.set(true);
        return;
      }

      const host = this.buttonHost().nativeElement;
      host.replaceChildren();
      googleAccounts.initialize({
        client_id: environment.googleClientId,
        callback: (response) => {
          if (this.pending()) return;
          if (response.credential.length === 0) return;
          this.credential.emit(response.credential);
        },
      });
      googleAccounts.renderButton(host, {
        theme: 'outline',
        size: 'large',
        width: 320,
        text: 'continue_with',
        locale,
      });
      this.unavailable.set(false);
    } catch {
      this.unavailable.set(true);
    }
  }
}
