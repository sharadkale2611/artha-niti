import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return router.createUrlTree(['/auth/login']);
  }

  if (authService.hasAdminRole()) {
    return true;
  }

  if (authService.hasStaffRole()) {
    return router.createUrlTree(['/staff/dashboard']);
  }

  if (authService.hasSuperAdminRole()) {
    return router.createUrlTree(['/dashboard']);
  }

  return router.createUrlTree(['/auth/login']);
};