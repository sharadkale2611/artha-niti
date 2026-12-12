
import { Routes } from '@angular/router';

export const ORGANIZATION_PROFILE_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/organization-profile-list/organization-profile-list')
        .then(m => m.OrganizationProfileList)
  }
];
