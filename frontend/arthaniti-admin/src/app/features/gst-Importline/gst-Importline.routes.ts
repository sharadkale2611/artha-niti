import { Routes } from '@angular/router';

export const GSTImportLineComponent_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/gst-Importline-list/gst-Importline-list')
        .then(m => m.GSTImportLineListComponent)
  }
];