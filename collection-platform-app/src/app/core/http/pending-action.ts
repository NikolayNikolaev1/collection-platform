import { WritableSignal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

import { mapHttpError } from 'app/core/http/problem-details';

export async function runPendingAction<T>(options: {
  pending: WritableSignal<boolean>;
  error: WritableSignal<string | null>;
  translate: TranslateService;
  action: () => Promise<T>;
  mapError?: (error: unknown) => string;
}): Promise<T | null> {
  options.pending.set(true);
  options.error.set(null);

  try {
    return await options.action();
  } catch (error) {
    const message = options.mapError !== undefined ? options.mapError(error) : mapHttpError(error, options.translate);
    options.error.set(message);
    return null;
  } finally {
    options.pending.set(false);
  }
}
