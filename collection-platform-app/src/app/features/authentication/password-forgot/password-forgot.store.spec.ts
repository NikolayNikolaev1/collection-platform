import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { environment } from 'environments/environment';
import { AUTH_API_ROUTES } from 'app/core/auth/auth-routes';
import { PasswordForgotStore } from 'app/features/authentication/password-forgot/password-forgot.store';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('PasswordForgotStore', () => {
  let store: PasswordForgotStore;
  let httpMock: HttpTestingController;
  let translate: TranslateService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [PasswordForgotStore, provideHttpClient(), provideHttpClientTesting(), provideTranslateTesting()],
    });
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
    store = TestBed.inject(PasswordForgotStore);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('shows the frontend success message after 204', async () => {
    const resultPromise = store.submit({ email: 'ada@example.com' });
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.passwordForgot}`)
      .flush(null, { status: 204, statusText: 'No Content' });

    await expect(resultPromise).resolves.toBe(true);
    expect(store.error()).toBeNull();
    expect(store.success()).toBe(translate.instant('auth.forgot.success'));
    expect(store.pending()).toBe(false);
  });

  it('maps validation errors', async () => {
    const resultPromise = store.submit({ email: 'bad' });
    httpMock
      .expectOne(`${environment.apiBaseUrl}${AUTH_API_ROUTES.passwordForgot}`)
      .flush({ errors: { Email: ['Invalid email.'] } }, { status: 400, statusText: 'Bad Request' });

    await expect(resultPromise).resolves.toBe(false);
    expect(store.success()).toBeNull();
    expect(store.error()).toBe('Invalid email.');
    expect(store.pending()).toBe(false);
  });
});
