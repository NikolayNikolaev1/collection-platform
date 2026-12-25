import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';

import { AuthSessionStore } from 'app/core/auth/auth-session.store';
import { Navbar } from 'app/layout/navbar/navbar';
import { createTokens } from 'app/testing/auth.testing';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('Navbar', () => {
  let translate: TranslateService;

  beforeEach(async () => {
    sessionStorage.clear();
    await TestBed.configureTestingModule({
      imports: [Navbar],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting(), provideTranslateTesting()],
    }).compileComponents();
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
  });

  it('shows login and register when signed out', async () => {
    const fixture = TestBed.createComponent(Navbar);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain(translate.instant('nav.login'));
    expect(fixture.nativeElement.textContent).toContain(translate.instant('nav.register'));
  });

  it('shows logout when signed in', async () => {
    TestBed.inject(AuthSessionStore).setTokens(createTokens('ada@example.com'));

    const fixture = TestBed.createComponent(Navbar);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain(translate.instant('nav.logout'));
    expect(fixture.nativeElement.textContent).toContain('ada@example.com');
  });
});
