import { Routes } from '@angular/router';

export const TENANTUSER_ROLESCOMPONENET_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/tenantuser-role-list/tenantuser-role-list')
        .then(m => m.TenantUserRolesComponent)
  }
];