import { Routes } from '@angular/router';

export const TENANT_ONBOARDING_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/tenant-onboarding')
        .then(m => m.TenantOnboarding)
  }
];