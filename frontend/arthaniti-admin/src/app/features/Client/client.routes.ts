
import { Routes } from '@angular/router';

export const CLIENT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/client-list/client-list')
        .then(m => m.ClientListComponent)
  },
  {
    path: 'onboarding',
    loadComponent: () =>
      import('./pages/client-onboarding/client-onboarding')
        .then(m => m.ClientOnboarding)
  }
];
