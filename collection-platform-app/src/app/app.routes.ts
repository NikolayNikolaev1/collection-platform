import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('app/features/home/home.page').then((m) => m.HomePage),
  },
  {
    path: 'reset-password',
    loadComponent: () =>
      import('app/features/authentication/password-reset/password-reset.page').then((m) => m.PasswordResetPage),
  },
  {
    path: '**',
    loadComponent: () => import('app/features/not-found/not-found.page').then((m) => m.NotFoundPage),
  },
];
