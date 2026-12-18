import { Routes } from '@angular/router';

export const STAFF_PORTAL_ROUTES: Routes = [
  {
    path: 'dashboard',
    title: 'Staff Dashboard',
    loadComponent: () =>
      import('./dashboard/staff-dashboard')
        .then(m => m.StaffDashboard),
  },
  {
    path: 'profile',
    title: 'My Profile',
    loadComponent: () =>
      import('./profile/staff-profile')
        .then(m => m.StaffProfile),
  },
  {
    path: 'attendance',
    title: 'My Attendance',
    loadComponent: () =>
      import('./attendance/staff-attendance')
        .then(m => m.StaffAttendance),
  },
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full',
  },
];