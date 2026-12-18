import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../services/auth.service';

export const staffGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return router.createUrlTree(['/auth/login']);
  }

  if (authService.hasStaffRole()) {
    return true;
  }

  if (
    authService.hasSuperAdminRole() ||
    authService.hasAdminRole()
  ) {
    return router.createUrlTree(['/dashboard']);
  }

  return router.createUrlTree(['/auth/login']);
};