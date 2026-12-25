import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { firstValidationMessage, mapHttpError } from 'app/core/http/problem-details';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('problem details mapping', () => {
  let translate: TranslateService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideTranslateTesting()],
    });
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
  });

  it('returns the first validation message for 400 responses', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { errors: { Password: ['Password is too short.'] } },
    });

    expect(mapHttpError(error, translate, 'errors.generic')).toBe('Password is too short.');
  });

  it('maps 401 and 409 to translated errors', () => {
    expect(mapHttpError(new HttpErrorResponse({ status: 401 }), translate, 'errors.generic')).toBe(
      translate.instant('errors.unauthorized'),
    );
    expect(mapHttpError(new HttpErrorResponse({ status: 409 }), translate, 'errors.generic')).toBe(
      translate.instant('errors.conflict'),
    );
  });

  it('reads the first validation message from problem details', () => {
    expect(firstValidationMessage({ errors: { Email: ['Invalid email.'] } })).toBe('Invalid email.');
  });
});
