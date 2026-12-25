import { Injectable, inject, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

export const SUPPORTED_LANGUAGES = ['en', 'bg'] as const;
export type AppLanguage = (typeof SUPPORTED_LANGUAGES)[number];

const LANGUAGE_STORAGE_KEY = 'collection-platform.lang';
const DEFAULT_LANGUAGE: AppLanguage = 'en';

@Injectable({ providedIn: 'root' })
export class LanguageStore {
  private readonly translate = inject(TranslateService);

  readonly currentLang = signal<AppLanguage>(DEFAULT_LANGUAGE);

  async init(): Promise<void> {
    this.translate.addLangs([...SUPPORTED_LANGUAGES]);
    await this.use(this.readStoredLanguage());
  }

  async use(language: AppLanguage): Promise<void> {
    await firstValueFrom(this.translate.use(language));
    this.currentLang.set(language);
    localStorage.setItem(LANGUAGE_STORAGE_KEY, language);
    document.documentElement.lang = language;
  }

  private readStoredLanguage(): AppLanguage {
    const stored = localStorage.getItem(LANGUAGE_STORAGE_KEY);
    if (stored === null) return DEFAULT_LANGUAGE;
    return isAppLanguage(stored) ? stored : DEFAULT_LANGUAGE;
  }
}

function isAppLanguage(value: string): value is AppLanguage {
  return (SUPPORTED_LANGUAGES as readonly string[]).includes(value);
}
