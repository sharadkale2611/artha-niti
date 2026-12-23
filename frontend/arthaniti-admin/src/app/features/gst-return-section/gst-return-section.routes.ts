import { Routes } from '@angular/router';

export const GST_RETURNSECTION_LIST_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/gst-return-section-list/gst-return-section-list')
        .then(m => m.GSTReturnSectionListComponent)
  }
];