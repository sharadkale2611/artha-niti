import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../services/auth.service';

export const managementGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return router.createUrlTree(['/auth/login']);
  }

  if (
    authService.hasSuperAdminRole() ||
    authService.hasAdminRole()
  ) {
    return true;
  }

  if (authService.hasStaffRole()) {
    return router.createUrlTree(['/staff/dashboard']);
  }

  return router.createUrlTree(['/auth/login']);
};