import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { LanguageStore } from 'app/core/i18n/language.store';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('LanguageStore', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideTranslateTesting()],
    });
    seedTranslations(TestBed.inject(TranslateService));
  });

  it('defaults to English and persists the choice', async () => {
    const store = TestBed.inject(LanguageStore);
    await store.init();

    expect(store.currentLang()).toBe('en');
    expect(localStorage.getItem('collection-platform.lang')).toBe('en');
    expect(document.documentElement.lang).toBe('en');
  });

  it('restores Bulgarian from localStorage', async () => {
    localStorage.setItem('collection-platform.lang', 'bg');
    const store = TestBed.inject(LanguageStore);
    await store.init();

    expect(store.currentLang()).toBe('bg');
    expect(document.documentElement.lang).toBe('bg');
  });

  it('switches language and persists it', async () => {
    const store = TestBed.inject(LanguageStore);
    await store.init();
    await store.use('bg');

    expect(store.currentLang()).toBe('bg');
    expect(localStorage.getItem('collection-platform.lang')).toBe('bg');
  });
});
