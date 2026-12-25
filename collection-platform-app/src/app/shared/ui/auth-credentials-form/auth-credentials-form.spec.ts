import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { AuthCredentials } from 'app/core/auth/auth-credentials';
import { AuthCredentialsForm } from 'app/shared/ui/auth-credentials-form/auth-credentials-form';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('AuthCredentialsForm', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuthCredentialsForm],
      providers: [provideTranslateTesting()],
    }).compileComponents();
    seedTranslations(TestBed.inject(TranslateService));
  });

  it('emits credentials on submit', async () => {
    const fixture = TestBed.createComponent(AuthCredentialsForm);
    const emitted: AuthCredentials[] = [];
    fixture.componentInstance.submitted.subscribe((value) => emitted.push(value));
    fixture.detectChanges();

    fixture.componentInstance['model'].set({ email: 'ada@example.com', password: 'Password1!' });
    await fixture.componentInstance['onSubmit']();

    expect(emitted).toEqual([{ email: 'ada@example.com', password: 'Password1!' }]);
  });
});
