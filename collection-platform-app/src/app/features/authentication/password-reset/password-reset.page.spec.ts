import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';

import { PasswordResetPage } from 'app/features/authentication/password-reset/password-reset.page';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('PasswordResetPage', () => {
  let translate: TranslateService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PasswordResetPage],
      providers: [provideRouter([]), provideHttpClient(), provideTranslateTesting()],
    }).compileComponents();
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
  });

  it('shows an error when reset query params are missing', async () => {
    const fixture = TestBed.createComponent(PasswordResetPage);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain(translate.instant('auth.reset.missingParams'));
  });
});
