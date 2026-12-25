import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';

import { HomePage } from 'app/features/home/home.page';
import { provideTranslateTesting, seedTranslations } from 'app/testing/translate.testing';

describe('HomePage', () => {
  let translate: TranslateService;

  beforeEach(async () => {
    sessionStorage.clear();
    await TestBed.configureTestingModule({
      imports: [HomePage],
      providers: [provideHttpClient(), provideTranslateTesting()],
    }).compileComponents();
    translate = TestBed.inject(TranslateService);
    seedTranslations(translate);
  });

  it('renders the signed-out welcome copy', async () => {
    const fixture = TestBed.createComponent(HomePage);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain(translate.instant('home.title'));
  });
});
