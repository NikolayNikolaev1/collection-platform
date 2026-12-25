import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';

import { NotFoundPage } from 'app/features/not-found/not-found.page';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('NotFoundPage', () => {
  let translate: TranslateService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NotFoundPage],
      providers: [provideRouter([]), provideTranslateTesting()],
    }).compileComponents();
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
  });

  it('renders the not found copy', async () => {
    const fixture = TestBed.createComponent(NotFoundPage);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain(translate.instant('notFound.title'));
  });
});
