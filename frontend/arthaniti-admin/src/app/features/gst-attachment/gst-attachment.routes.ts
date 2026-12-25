import { Routes } from '@angular/router';

export const GSTAttachmentComponent_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./gst-attachment-list/gst-attachment-list')
        .then(m => m.GSTAttachmentsList)
  }
];