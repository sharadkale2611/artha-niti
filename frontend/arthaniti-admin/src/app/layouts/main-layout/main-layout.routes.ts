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
      {
        path: 'dashboard',
        loadComponent: () =>
          import('../../features/dashboard/dashboard').then((m) => m.Dashboard),
      },
     // ========== Module Permission Matrix ==========
       {
        path: 'admin/module-permission-matrix',
        loadChildren: () =>
          import('../../features/module-permission-matrix/module-permission-matrix.routes')
            .then((m) => m.MODULEPERMISSIONMATRIX_ROUTES),
      },
      // ==============================================
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
    ],
  },
];
