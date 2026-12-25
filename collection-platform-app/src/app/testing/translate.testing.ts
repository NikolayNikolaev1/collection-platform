import { Provider } from '@angular/core';
import { TranslateService, provideTranslateService } from '@ngx-translate/core';

import bg from '../../../public/i18n/bg.json';
import en from '../../../public/i18n/en.json';

export function provideTranslateTesting(): Provider[] {
  return [provideTranslateService({ lang: 'en', fallbackLang: 'en' })];
}

export function seedTranslations(translate: TranslateService): void {
  translate.setTranslation('en', en);
  translate.setTranslation('bg', bg);
  translate.use('en');
}
