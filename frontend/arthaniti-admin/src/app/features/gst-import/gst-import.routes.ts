import { Routes } from '@angular/router';

export const GST_IMPORT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/gst-impo/gst-import-list')
        .then(m => m.GSTImportList)
  }
];