import { inject } from '@angular/core';
import { CanActivateFn, Router, Routes } from '@angular/router';

import { AuthService } from '../../core/services/auth.service';

const menuManagementGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAuthenticated()) {
    return router.createUrlTree(['/auth/login']);
  }

  return auth.hasSuperAdminRole()
    ? true
    : router.createUrlTree([
        auth.hasStaffRole()
          ? '/staff/dashboard'
          : '/dashboard'
      ]);
};

export const MENU_MANAGEMENT_ROUTES: Routes = [
  {
    path: '',
    canActivate: [menuManagementGuard],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./pages/menu-list/menu-list')
            .then(m => m.MenuList)
      },
      {
        path: 'permissions/:menuId',
        loadComponent: () =>
          import('./pages/menu-permissions/menu-permissions')
            .then(m => m.MenuPermissions)
      }
    ]
  }
];