import { Injectable, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';

type NotificationKind = 'success' | 'error';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);

  success(messageKey: string): void {
    this.show(this.translate.instant(messageKey), 'success');
  }

  error(messageKey: string): void {
    this.show(this.translate.instant(messageKey), 'error');
  }

  private show(message: string, kind: NotificationKind): void {
    this.snackBar.open(message, this.translate.instant('common.close'), {
      duration: 4000,
      horizontalPosition: 'center',
      verticalPosition: 'bottom',
      panelClass: kind === 'success' ? 'snackbar-success' : 'snackbar-error',
    });
  }
}
