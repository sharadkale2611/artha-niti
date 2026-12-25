import { Routes } from '@angular/router';

import { MainLayout } from './main-layout';

import { authGuard } from '../../core/guards/auth.guard';
import { adminGuard } from '../../core/guards/admin.guard';
import { managementGuard } from '../../core/guards/management.guard';
import { staffGuard } from '../../core/guards/staff.guard';

export const MAIN_ROUTES: Routes = [
  {
    path: '',
    component: MainLayout,
    canActivate: [authGuard],

    children: [

      // ==========================================
      // STAFF PORTAL
      // ==========================================
      {
        path: 'staff',
        canActivate: [staffGuard],
        canActivateChild: [staffGuard],

        loadChildren: () =>
          import('../../features/staff-portal/staff-portal.routes')
            .then(m => m.STAFF_PORTAL_ROUTES),
      },

      // ==========================================
      // SUPER ADMIN & TENANT ADMIN
      // ==========================================
      {
        path: '',
        canActivate: [managementGuard],
        canActivateChild: [managementGuard],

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

          // BILLING
          {
            path: 'billing',
            loadChildren: () =>
              import('../../features/billing/billing.routes')
                .then(m => m.BILLING_ROUTES),
          },

          // SUBSCRIPTION PLANS
          {
            path: 'subscription-plans',
            loadChildren: () =>
              import('../../features/subscription-plan/subscription-plan.routes')
                .then(m => m.SUBSCRIPTION_PLANS_ROUTES),
          },

          // MODULE PERMISSION MATRIX
          {
            path: 'admin/module-permission-matrix',
            loadChildren: () =>
              import('../../features/module-permission-matrix/module-permission-matrix.routes')
                .then(m => m.MODULEPERMISSIONMATRIX_ROUTES),
          },

          // MASTER DATA - LOCATIONS
          {
            path: 'masterdata/locations',
            loadChildren: () =>
              import('../../features/masterdata/locations/locations.routes')
                .then(m => m.LOCATIONS_ROUTES),
          },

          // MODULES & FEATURES
          {
            path: 'modules-features',
            loadChildren: () =>
              import('../../features/modules-features/modules-features.routes')
                .then(m => m.MODULES_FEATURES_ROUTES),
          },

          // PLAN MODULE MAPPING
          {
            path: 'plan-module-mapping',
            loadChildren: () =>
              import('../../features/plan-module-mapping/plan-module-mapping.routes')
                .then(m => m.PLAN_MODULE_MAPPINGCOMPONENT_ROUTES),
          },

          // TENANT MODULE
          {
            path: 'tenant-module-list',
            loadChildren: () =>
              import('../../features/tenant-module/tenant-module.routes')
                .then(m => m.TENANTMODULE_LISTCOMPONENET_ROUTES),
          },

          // ORGANIZATION PROFILE
          {
            path: 'organization-profile',
            loadChildren: () =>
              import('../../features/Organization-Profile/organization-profile-route')
                .then(m => m.ORGANIZATION_PROFILE_ROUTES),
          },

          // STAFF MANAGEMENT
          {
            path: 'tenant-staff',
            title: 'Staff Management',

            loadChildren: () =>
              import('../../features/staff/staff.routes')
                .then(m => m.STAFF_ROUTES),
          },

          // TENANT USER ROLES
          {
            path: 'tenantuser-role-list',
            loadChildren: () =>
              import('../../features/tenantuser-role/tenantuser-role.routes')
                .then(m => m.TENANTUSER_ROLESCOMPONENET_ROUTES),
          },

          // CLIENTS
          {
            path: 'clients',
            canActivate: [adminGuard],

            loadChildren: () =>
              import('../../features/Client/client.routes')
                .then(m => m.CLIENT_ROUTES),
          },

          // DOCUMENT MANAGEMENT
          {
            path: 'document-management',
            loadChildren: () =>
              import('../../features/document-management/document-management.routes')
                .then(m => m.DOCUMENT_MANAGEMENT_ROUTES),
          },
//           // TAX RATE MANAGEMENT
//           {
//   path: 'tax-rates',
//   loadChildren: () =>
//     import('../../features/Tax-Rate/tax-rate.routes')
//       .then(m => m.TAX_RATE_ROUTES)
// },
          // Client GST Registration
          
          // ==========================================
          // GST MANAGEMENT
          // ==========================================
          //  GST REGISTRATION
          {
            path: 'gst-registration',
            canActivate: [adminGuard],
            loadChildren: () =>
              import('../../features/gst-registrations/gst-registrations.routes')
                .then(m => m.GST_REGISTRATIONS_ROUTES),
          },

          // CLIENT GST REGISTRATION
          {
            path: 'client-gst-registration',
            canActivate: [adminGuard],
            loadChildren: () =>
              import('../../features/client-gst-registration/client-gst-registration.routes')
                .then(m => m.CLIENT_GST_REGISTRATION_ROUTES),
          },

          // CLIENT GST LOCATIONS
          {
            path: 'clientgst-location',
            canActivate: [adminGuard],
            loadChildren: () =>
              import('../../features/clientgst-location/clientgst-location.routes')
                .then(m => m.CLIENTGST_LOCATIONLIST_COMPONENT_ROUTES),
          },

          // TAX RATES
          {
            path: 'tax-rates',
            canActivate: [adminGuard],
            loadChildren: () =>
              import('../../features/Tax-Rate/tax-rate.routes')
                .then(m => m.TAX_RATE_ROUTES),
          },

          // TAX GROUPS
          {
            path: 'tax-groups',
            canActivate: [adminGuard],
            loadChildren: () =>
              import('../../features/Tax-Group/tax-group.routes')
                .then(m => m.TAX_GROUP_ROUTES),
          },

          // GST TRANSACTIONS
          {
          path: 'clientgst-location',
         loadChildren: () =>
          import('../../features/clientgst-location/clientgst-location.routes')
          .then(m => m.CLIENTGST_LOCATIONLIST_COMPONENT_ROUTES),
          },
            // GST IMPORT
          {
            path: 'gst-import',
            loadChildren: () =>
              import('../../features/gst-import/gst-import.routes')
                .then(m => m.GST_IMPORT_ROUTES),
          },
          {
            path: 'gst-transactions',
            canActivate: [adminGuard],
            loadChildren: () =>
              import('../../features/gst-transactions/gst-transactions.routes')
                .then(m => m.GST_TRANSACTIONS_ROUTES),
          },

          {
            path: 'gst-Importline',
            loadChildren: () =>
              import('../../features/gst-Importline/gst-Importline.routes')
                .then(m => m.GSTImportLineComponent_ROUTES),
          },
          {
            path: 'gst-returns',
            loadChildren: () =>
              import('../../features/gst-returns/gst-returns.routes')
                .then(m => m.GST_RETURNS_ROUTES),
          },
          // GST ATTACHMENTS
          {
            path: 'gst-attachments',
            canActivate: [adminGuard],
            loadChildren: () =>
              
              import('../../features/gst-attachment/gst-attachment.routes').then(m => m.GSTAttachmentComponent_ROUTES)
          },
        ],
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