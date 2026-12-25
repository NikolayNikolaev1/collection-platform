import { HttpErrorResponse } from '@angular/common/http';
import { TranslateService } from '@ngx-translate/core';

import { HttpValidationProblemDetails, ProblemDetails } from 'app/core/api';

export function mapHttpError(
  error: unknown,
  translate: TranslateService,
  fallbackKey: string = 'errors.generic',
): string {
  if (!(error instanceof HttpErrorResponse)) return translate.instant(fallbackKey);

  if (error.status === 400) {
    const validationMessage = firstValidationMessage(error.error);
    return validationMessage ?? translate.instant('errors.validation');
  }

  if (error.status === 401) return translate.instant('errors.unauthorized');
  if (error.status === 409) return translate.instant('errors.conflict');

  return firstProblemMessage(error.error) ?? translate.instant(fallbackKey);
}

export function firstValidationMessage(body: unknown): string | null {
  if (body === null || body === undefined || typeof body !== 'object') return null;

  const problem = body as HttpValidationProblemDetails;
  const errors = problem.errors ?? null;
  if (errors === null) {
    return firstProblemMessage(problem);
  }

  for (const messages of Object.values(errors)) {
    if (messages !== undefined && messages.length > 0) return messages[0];
  }

  return firstProblemMessage(problem);
}

function firstProblemMessage(problem: ProblemDetails | HttpValidationProblemDetails | null | undefined): string | null {
  if (problem === null || problem === undefined) return null;
  if (typeof problem.detail === 'string' && problem.detail.length > 0) return problem.detail;
  if (typeof problem.title === 'string' && problem.title.length > 0) return problem.title;
  return null;
}
