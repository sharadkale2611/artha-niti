
import { Routes } from '@angular/router';

export const GST_RETURNS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/gst-returns-list/gst-returns-list')
        .then(m => m.GSTReturnsListComponent),
  },
];
