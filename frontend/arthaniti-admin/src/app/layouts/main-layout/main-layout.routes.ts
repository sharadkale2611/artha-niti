import { Routes } from '@angular/router';

import { MainLayout } from './main-layout';
import { authGuard } from '../../core/guards/auth.guard';
import { adminGuard } from '../../core/guards/admin.guard';

export const MAIN_ROUTES: Routes = [
  {
    path: '',
    component: MainLayout,
    canActivate: [authGuard, adminGuard],

    children: [

      // DASHBOARD
      {
        path: 'dashboard',
        loadComponent: () =>
          import('../../features/dashboard/dashboard')
            .then(m => m.Dashboard),
      },

      // CREATE TENANT
      {
        path: 'tenants/new',
        loadChildren: () =>
          import(
            '../../features/tenant-onboarding/tenant-onboarding.routes'
          ).then(m => m.TENANT_ONBOARDING_ROUTES),
      },

      // EDIT TENANT
      {
        path: 'tenants/:tenantId/edit',
        loadComponent: () =>
          import(
            '../../features/tenant-onboarding/pages/tenant-onboarding'
          ).then(m => m.TenantOnboarding),
      },

      // TENANT MANAGEMENT
      {
        path: 'tenants',
        loadChildren: () =>
          import(
            '../../features/tenants/tenants.routes'
          ).then(m => m.TENANTS_ROUTES),
      },

      // TENANT USERS
      {
        path: 'tenant-users',
        loadChildren: () =>
          import(
            '../../features/tenant-users/tenant-users.routes'
          ).then(m => m.TENANT_USERS_ROUTES),
      },

      // DEFAULT ROUTE
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },

    ],
  },
];