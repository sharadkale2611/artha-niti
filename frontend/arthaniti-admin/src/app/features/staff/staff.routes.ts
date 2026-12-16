
import { Routes } from '@angular/router';

export const STAFF_ROUTES: Routes = [
  {
    path: '',
    title: 'Staff Management',
    loadComponent: () =>
      import('./pages/staff-list/staff-list')
        .then(m => m.StaffListComponent)
  }
];
