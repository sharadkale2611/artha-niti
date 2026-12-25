import { Routes } from '@angular/router';

export const GST_REGISTRATIONS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/gst-registrations-list/gst-registrations-list')
        .then(m => m.GSTRegistrationsList)
  },
  {
    path: 'add',
    loadComponent: () =>
      import('./pages/gst-registration-add/gst-registration-add')
        .then(m => m.GSTRegistrationAdd)
  },
  {
    path: ':registrationId',
    loadComponent: () =>
      import('./pages/gst-registration-detail/gst-registration-detail')
        .then(m => m.GSTRegistrationDetail)
  }
];