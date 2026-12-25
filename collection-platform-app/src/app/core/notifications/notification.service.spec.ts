import { TestBed } from '@angular/core/testing';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';

import { NotificationService } from 'app/core/notifications/notification.service';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('NotificationService', () => {
  let service: NotificationService;
  let translate: TranslateService;
  let snackBar: { open: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    snackBar = { open: vi.fn() };
    TestBed.configureTestingModule({
      providers: [provideTranslateTesting(), { provide: MatSnackBar, useValue: snackBar }],
    });
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
    service = TestBed.inject(NotificationService);
  });

  it('opens a success snackbar with the success panel class', () => {
    service.success('auth.login.success');

    expect(snackBar.open).toHaveBeenCalledWith(
      translate.instant('auth.login.success'),
      translate.instant('common.close'),
      expect.objectContaining({ panelClass: 'snackbar-success' }),
    );
  });

  it('opens an error snackbar with the error panel class', () => {
    service.error('errors.generic');

    expect(snackBar.open).toHaveBeenCalledWith(
      translate.instant('errors.generic'),
      translate.instant('common.close'),
      expect.objectContaining({ panelClass: 'snackbar-error' }),
    );
  });
});
