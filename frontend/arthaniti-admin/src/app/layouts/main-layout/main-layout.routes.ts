import { Routes } from '@angular/router';

import { MainLayout } from './main-layout';
import { authGuard } from '../../core/guards/auth.guard';
import { adminGuard } from '../../core/guards/admin.guard';

export const MAIN_ROUTES: Routes = [
  {
    path: '',
    component: MainLayout,
    //canActivate: [authGuard, adminGuard],
    canActivate: [authGuard],

    children: [

      // DASHBOARD
      {
        path: 'dashboard',
        loadComponent: () =>
          import('../../features/dashboard/dashboard')
            .then(m => m.Dashboard),
      },

      // USERS & ROLES
      {
        path: 'user-roles',
        loadComponent: () =>
          import('../../features/user-roles/pages/user-roles-list/user-roles-list')
            .then(m => m.UserRolesList),
      },
     {
        path: 'tenants',
        loadChildren: () =>
          import('../../features/tenants/tenants.routes').then(
            (m) => m.TENANTS_ROUTES
          ),
      },
      {
        path: 'tenant-users',
        loadChildren: () =>
          import('../../features/tenant-users/tenant-users.routes')
            .then(m => m.TENANT_USERS_ROUTES)
      },

      {
        path: 'billing',
        loadChildren: () =>
          import('../../features/billing/billing.routes')
            .then(m => m.BILLING_ROUTES),
      },

      {
        path: 'tenants/new',
        loadChildren: () =>
          import('../../features/tenant-onboarding/tenant-onboarding.routes')
            .then(m => m.TENANT_ONBOARDING_ROUTES)
      },
      {
        path: 'subscription-plans',
        loadChildren: () =>
          import('../../features/subscription-plan/subscription-plan.routes')
            .then(m => m.SUBSCRIPTION_PLANS_ROUTES)
      },
          
      {
        path: 'admin/module-permission-matrix',
        loadChildren: () =>
          import('../../features/module-permission-matrix/module-permission-matrix.routes')
            .then((m) => m.MODULEPERMISSIONMATRIX_ROUTES),
      },

      // MASTER DATA - LOCATIONS
      {
        path: 'masterdata/locations',
        loadChildren: () =>
          import('../../features/masterdata/locations/locations.routes')
            .then(m => m.LOCATIONS_ROUTES),
      },


      // CREATE TENANT
      {
        path: 'tenants/new',
        loadChildren: () =>
          import('../../features/tenant-onboarding/tenant-onboarding.routes')
            .then(m => m.TENANT_ONBOARDING_ROUTES),
      },

      // EDIT TENANT
      {
        path: 'tenants/:tenantId/edit',
        loadComponent: () =>
          import('../../features/tenant-onboarding/pages/tenant-onboarding')
            .then(m => m.TenantOnboarding),
      },

      // TENANT MANAGEMENT
      {
        path: 'tenants',
        loadChildren: () =>
          import('../../features/tenants/tenants.routes')
            .then(m => m.TENANTS_ROUTES),
      },

      // TENANT USERS
      {
        path: 'tenant-users',
        loadChildren: () =>
          import('../../features/tenant-users/tenant-users.routes')
            .then(m => m.TENANT_USERS_ROUTES),
      },

      // MODULE PERMISSION MATRIX
      {
        path: 'admin/module-permission-matrix',
        loadChildren: () =>
          import('../../features/module-permission-matrix/module-permission-matrix.routes')
            .then(m => m.MODULEPERMISSIONMATRIX_ROUTES),
      },

      // MODULES & FEATURES
      {
        path: 'modules-features',
        loadChildren: () =>
          import('../../features/modules-features/modules-features.routes')
            .then(m => m.MODULES_FEATURES_ROUTES),
      },

      //plan-module-mapping
       {
        path: 'plan-module-mapping',
        loadChildren: () =>
          import(
            '../../features/plan-module-mapping/plan-module-mapping.routes'
          ).then(m => m.PLAN_MODULE_MAPPINGCOMPONENT_ROUTES),
      },
      // tenant-module
{
  path: 'tenant-module-list',
  loadChildren: () =>
    import(
      '../../features/tenant-module/tenant-module.routes'
    ).then(m => m.TENANTMODULE_LISTCOMPONENET_ROUTES),
},
{
  path: 'organization-profile',
  loadChildren: () =>
    import('../../features/Organization-Profile/organization-profile-route')
      .then(m => m.ORGANIZATION_PROFILE_ROUTES)
},
{
  path: 'tenant-staff',
        title: 'Staff Management',
  loadChildren: () =>
    import('../../features/staff/staff.routes')
      .then(m => m.STAFF_ROUTES)
},
{
  path: 'tenantuser-role-list',
  loadChildren: () =>
    import(
      '../../features/tenantuser-role/tenantuser-role.routes'
    ).then(m => m.TENANTUSER_ROLESCOMPONENET_ROUTES),
},
{
  path: 'clients',
  canActivate: [adminGuard],
  loadChildren: () =>
    import('../../features/Client/client.routes')
      .then(m => m.CLIENT_ROUTES),
},

{
  path: 'document-management',
  loadChildren: () =>
    import('../../features/document-management/document-management.routes')
      .then(m => m.DOCUMENT_MANAGEMENT_ROUTES),
},
{
  path: 'clientgst-location',
  loadChildren: () =>
    import('../../features/clientgst-location/clientgst-location.routes')
      .then(m => m.CLIENTGST_LOCATIONLIST_COMPONENT_ROUTES),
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
